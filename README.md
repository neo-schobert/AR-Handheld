# 📱 Smartphone Augmented Reality — Unity Project

Augmented Reality application developed with **Unity** and **AR Foundation** as part of a mobile AR laboratory project.

The application demonstrates **plane detection**, **image tracking**, and **spatial interaction** between a real-world marker and virtual 3D content.

---

## 🚀 Project Overview

This project implements an AR experience where a physical printed **logo marker** interacts with a virtual play area placed in the real environment.

### Main Features

✅ Plane detection  
✅ Tap-to-place play area (GameBoard)  
✅ Image marker tracking  
✅ Spatial interaction logic  
✅ Real-time aligned 3D object  
✅ Marker-dependent activation

---

## 🧠 Application Concept

1. The environment is scanned to detect horizontal planes.
2. The user taps a detected surface to place a **GameBoard**.
3. A printed logo acts as an AR marker.
4. When the marker enters the GameBoard:
   - a 3D model appears,
   - a cogwheel aligns perfectly with the marker,
   - the cogwheel rotates continuously.
5. When the marker leaves the area or is lost, the model disappears.

The interaction links **real-world motion** with **virtual behavior**.

---

## 🛠️ Technologies Used

- Unity
- AR Foundation
- ARCore (Android)
- Unity New Input System
- Blender (3D modeling)

---

## 🎨 3D Modeling

The logo is being fully modeled using **Blender** and then imported into Unity.

Currently implemented:

- ✅ Mechanical cogwheel

Work in progress:

- 🔄 Complete logo composed of:
  - the cogwheel,
  - a humanoid 3D face.

## ⚙️ Requirements

### Software

- Unity **2022 LTS** (recommended)
- Android Build Support
- AR Foundation package
- ARCore XR Plugin
- Android device compatible with ARCore

---

## ▶️ How to Run the Project

### 1. Clone repository

```bash
git clone https://github.com/neo-schobert/AR-Handheld
```

### 2. Open the Project in Unity

Open **Unity Hub**, then:

- Click **Open Project**
- Select the cloned repository folder

The project should automatically load with all required scenes and assets.

---

### 3. Verify XR Configuration

In Unity, open:
Edit → Project Settings → XR Plug-in Management

Enable:

- ✅ **ARCore** (Android tab)

---

### 4. Verify Android Build Settings

Open:
Edit → Project Settings → Player → Android

Check the following parameters:

- **Minimum API Level** → Android 10 (API 29)
- **Graphics APIs** → OpenGLES3 only (disable Vulkan)

---

### 5. Build and Deploy to Device

1. Connect an **ARCore-compatible Android device**
2. Enable **Developer Mode** and **USB Debugging**
3. In Unity, open:
   File → Build Settings

4. Select **Android**
5. Click **Build And Run**

The application will install automatically on the connected device.

When launching the application for the first time, allow **camera permissions**.

---

## 📱 Application Usage

1. Move the phone to scan the environment.
2. Wait until detected planes appear.
3. Tap on a detected surface to place the **GameBoard**.
4. Present the printed marker in front of the camera.
5. Move the marker inside or outside the play area to trigger the interaction.
