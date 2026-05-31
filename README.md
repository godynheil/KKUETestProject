# Unreal Engine 5.6 Sample Project (KK Demo)

This is a default Unreal Engine 5.6 template project used to demonstrate and validate end-to-end **KK** version control workflows.

Code files and configuration are stored on GitHub, while large assets (such as `.uasset` files) are stored on Google Drive as content-addressed objects and managed via KK pointers.

---

## 🚀 How to Clone and Set Up This Project

To get started with this project, you will need **KK** installed on your machine.

### Step 1: Clone the Project

Run the following command to clone the project history from GitHub and prepare your local repository:

```bash
kk clone git:https://github.com/godynheil/KKUETestProject.git
```

### Step 2: Configure Google Drive Remote

Since large binaries are stored on Google Drive, connect to the public Drive folder. This project uses folder ID `1nz5DPRZnP1zlmnuKPeY4f9kNfKF71nSC`.

1. Run the gdrive setup:

   ```bash
   kk setup gdrive --folder 1nz5DPRZnP1zlmnuKPeY4f9kNfKF71nSC
   ```

1. Follow the browser prompt to authorize access to Google Drive.

### Step 3: Pull and Materialize Large Assets

Once configured, run the following command to download and materialize all large `.uasset` and binary files:

```bash
kk pull-file .
```

You can now open the project in Unreal Engine 5.6!

---

## 🔧 Workflows

### Staging and Committing Changes

When you add new assets, KK automatically handles them. You do not need to manually specify what to track; KK defaults to tracking all non-code files (like `.uasset`, `.png`, `.wav`, etc.) as pointers:

```bash
# Work on your project normally in Unreal Engine, then stage all changes:
kk add .

# Create a Git commit:
kk commit -m "feat: add new level asset"

# Push code to GitHub and binary objects to Google Drive:
kk push
```

---

## 🔗 Links

- **GitHub Repository**: [https://github.com/godynheil/KKUETestProject.git](https://github.com/godynheil/KKUETestProject.git)
- **Google Drive Storage**: [Public Folder Link](https://drive.google.com/drive/folders/1nz5DPRZnP1zlmnuKPeY4f9kNfKF71nSC)
- **KK Homepage**: [https://kkvcs.com](https://kkvcs.com)
