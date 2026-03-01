using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class BoardPlacement : MonoBehaviour
{
    [Header("AR Components")]
    public ARRaycastManager raycastManager;
    public ARTrackedImageManager trackedImageManager;
    public ARPlaneManager planeManager; // pour pouvoir désactiver les plans si besoin

    [Header("Prefabs")]
    public GameObject gameBoardPrefab;      // Plateau
    public GameObject cogwheelPrefab;       // La cogwheel qui représente le marker

    [Header("Cogwheel Settings")]
    public float cogwheelRotationSpeed = 30f; // degrés/seconde

    private GameObject spawnedBoard;
    [HideInInspector] public GameObject markerInstance; // maintenant c'est le cogwheel
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        EnhancedTouchSupport.Enable();
    }

    void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        EnhancedTouchSupport.Disable();
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    void Update()
    {
        HandleBoardPlacement();
        HandleMarkerRotation();
    }

    // --- Placement du GameBoard ---
    private void HandleBoardPlacement()
    {
        if (Touch.activeTouches.Count == 0)
            return;

        Touch touch = Touch.activeTouches[0];
        if (touch.phase != UnityEngine.InputSystem.TouchPhase.Began)
            return;

        if (raycastManager.Raycast(touch.screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            Quaternion boardRotation = Quaternion.Euler(90f, hitPose.rotation.eulerAngles.y, 0f);

            if (spawnedBoard == null)
            {
                spawnedBoard = Instantiate(gameBoardPrefab, hitPose.position, boardRotation);

                if (spawnedBoard.GetComponent<Collider>() == null)
                {
                    BoxCollider bc = spawnedBoard.AddComponent<BoxCollider>();
                    bc.isTrigger = true;
                }

                // Désactive les plans pour stabiliser
                planeManager.enabled = false;
                foreach (var plane in planeManager.trackables)
                    plane.gameObject.SetActive(false);
            }
            else
            {
                spawnedBoard.transform.SetPositionAndRotation(hitPose.position, boardRotation);
            }
        }
    }

    // --- Rotation continue du markerInstance (cogwheel) ---
    private void HandleMarkerRotation()
    {
        if (markerInstance != null)
        {
            markerInstance.transform.Rotate(Vector3.up, cogwheelRotationSpeed * Time.deltaTime, Space.Self);
        }
    }

    // --- Suivi du marker détecté et instanciation du cogwheel ---
   private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
{
    // Nouveaux markers détectés
    foreach (var trackedImage in eventArgs.added)
    {
        if (spawnedBoard != null && markerInstance == null)
        {
            if (IsImageInsideBoard(trackedImage.transform.position))
            {
                // Instancie la cogwheel à la position du marker détecté, à plat
                Vector3 spawnPos = trackedImage.transform.position;
                Quaternion spawnRot = Quaternion.Euler(90f, 0f, 0f);
                markerInstance = Instantiate(cogwheelPrefab, spawnPos, spawnRot);
            }
        }
    }

    // Marker existant suit la position du marker AR
    foreach (var trackedImage in eventArgs.updated)
    {
        if (markerInstance != null)
        {
            if (IsImageInsideBoard(trackedImage.transform.position))
            {
                markerInstance.transform.position = trackedImage.transform.position;
            }
            else
            {
                Destroy(markerInstance);
                markerInstance = null;
            }
        }
        else
        {
            // Si pas de cogwheel et que l'image revient dans le plateau
            if (spawnedBoard != null && IsImageInsideBoard(trackedImage.transform.position))
            {
                Vector3 spawnPos = trackedImage.transform.position;
                Quaternion spawnRot = Quaternion.Euler(90f, 0f, 0f);
                markerInstance = Instantiate(cogwheelPrefab, spawnPos, spawnRot);
            }
        }
    }

    // Supprime le marker (cogwheel) si l'image disparaît
    foreach (var trackedImage in eventArgs.removed)
    {
        if (markerInstance != null)
        {
            Destroy(markerInstance);
            markerInstance = null;
        }
    }
}

// Vérifie si la position est dans le plateau
private bool IsImageInsideBoard(Vector3 imagePosition)
{
    if (spawnedBoard == null) return false;

    Ray ray = new Ray(imagePosition + Vector3.up * 0.1f, Vector3.down); // léger offset pour éviter d'être dans le plateau
    if (Physics.Raycast(ray, out RaycastHit hit, 1f)) // 1m max
    {
        if (hit.collider.gameObject == spawnedBoard)
            return true;
    }

    return false;
}

}