

# Attendee Requirements  
**Hands-On Lab: Build a Copilot Agent Now with C# and Modern DevOps**  
**Date:** Monday, Sept 8, 2025 • **Time:** 9:00 AM – 6:00 PM

---

## Supported Systems & Rights
- **Operating systems:** Windows 10/11 or **macOS Sequoia** (latest patch)
- **Local Administrator rights:** **Required** (install, network, Docker)
- **Corporate devices:** Ensure security software allows Docker, Git, GitHub, Azure CLI, and local LAN access

---

## Hardware & Network
- **CPU:** 4+ cores (**8+ recommended**)
- **RAM (system):**  
  - **Minimum:** 8 GB (works but slow, especially with local LLMs)  
  - **Recommended:** **16 GB+** (smooth dev)  
  - **Ideal for local LLMs:** **32 GB+**
- **Disk (free):**  
  - **Docker images/artifacts:** 10–15 GB  
  - **Local LLM models:** plan **10–25 GB** extra (per model & quantization)
- **GPU (optional but helpful):**  
  - Windows/NVIDIA: recent drivers; CUDA speeds up local LLMs  
  - macOS Apple Silicon: Core ML acceleration improves throughput  
  - CPU-only is fine but much **slower**
- **Network:** Reliable internet. Conference will provide Wi-Fi but can be limited

  > Please pre-download tools/models and install before-hand.  

---

## Accounts & Access (Everyone)
- **GitHub account** (free is OK)
  - **GitHub CLI** (`gh`) for auth/repo ops
  - **GitHub Models** access: create a **Personal Access Token (PAT)** (no special scopes) to use as your inference provider
- *(Cloud track only)* **Azure subscription** with rights to create:
  - You will need to be a subscription **owner**. 
  - If you want to have any attempt at security, you'll need the ability to create & manage Entra App Registrations. It's always recommended that your use a Dev/Test subscritpion in a Dev/Teset Entra Tenant. If you're *not* a Tenant Global Administrator, you can read more at [Application registration permissions for custom roles in Microsoft Entra ID](https://learn.microsoft.com/en-us/entra/identity/role-based-access-control/custom-available-permissions)
  - **Azure CLI** (`az`) installed and able to `az login`

> **GHAS note:** Public repos include Secret Scanning & Code Scanning by default. Private repos may require GHAS licensing.

---

## Everyone — Software to Install
- **Git** (latest)
- **.NET SDK** 8.x (LTS) or 9.x (latest)
- **Editor/IDE**
  - **VS Code** latest, [Non-insiders] (Windows/macOS)
    - C# Dev Tools extension
  - **Visual Studio 2022** latest (17.14.13) Professional or Enterprise (Windows) with workloads: *ASP.NET and web*, *.NET desktop*, *(optional)* Azure development 
  - *(Visual Studio for Mac is retired and will **not** work — use VS Code on macOS)*
- **Docker Desktop** (latest)  
  - Windows: enable **WSL 2** backend & virtualization in BIOS/UEFI  
  - Assign ≥ **4 CPUs** and **8–16 GB RAM** to Docker if available
- **Terminal**
  - Windows Terminal or **PowerShell 7+** (Windows)  
  - Terminal app (macOS)
- **Modern browser:** Edge or Chrome (Firefox and Safari may work but we're not testing with them)

**Quick sanity checks**
```bash
git --version
dotnet --info
docker run hello-world
```

---

## Choose Your Track

### Track A — Self-Hosted AI (Ollama / LM Studio)
**Install in addition to the “Everyone” list above:**
- **Ollama**
- **Pre-download the following two models**:
  - llama3.2
  - all-minilm
- **GitHub Actions self-hosted runner**
  - You’ll register it to your repo during the lab (for local CI tasks)
  - Local vector DB via Docker (e.g., **Qdrant**) for a RAG add-on

    ``` shell
    docker pull qdrant/qdrant:dev
    ```

**Performance guidance**
- **Best:** 8+ CPU threads, **32 GB RAM**, 25–40 GB free SSD  
- **OK:** 4 cores, **16 GB RAM**, 20–25 GB free SSD  
- **Low end (8 GB):** use smallest quantized models; expect slow tokens & possible OOM if Docker is active

**Preflight (run)**
```bash
ollama --version
ollama pull llama3.2
ollama run llama3.2 "Say hello in one short sentence."
```

---

### Track B — Cloud-Hosted AI (Azure App Service / Azure Container Apps)
**Install in addition to the “Everyone” list:**
- **Azure CLI** (`az`) and ability to `az login`
- **GitHub-hosted Actions**: no install needed (we’ll add workflow YAML)
- **GitHub Actions secrets** you’ll set during the lab:
  - `GITHUB_MODELS_TOKEN` (your PAT for GitHub Models)
  - `AZURE_CREDENTIALS` (publish profile or SP JSON), `AZURE_RESOURCE_GROUP`, `AZURE_APP_NAME` *or* `AZURE_CONTAINERAPPS_NAME`, `AZURE_REGISTRY_*` (if using ACR)

**Preflight (run)**
```bash
git --version
dotnet --info
docker run hello-world   # if building/pushing containers
az version && az login
gh --version && gh auth login
```

**Resource/time notes**
- Free/low tiers are fine for class demos; choose a close Azure region
- Container pushes are large (hundreds of MB); strong Wi-Fi or wired helps

---

## Optional but Helpful
- **GitHub Desktop** (easy Git UX)
- **Postman** or **HTTPie** (quick API checks)
- Pre-seed **USB-C SSD** with images/models if your organization blocks large downloads

---

## Troubleshooting Quick Tips
- **Local LLM is slow or OOM:** close apps, choose a **smaller quantized model**, reduce context window; pause Docker heavy tasks during generation
- **Docker build slow:** increase Docker Desktop resources; stop local model while building

---

## Direct Links (for convenience)
- Git: https://git-scm.com/downloads  
- .NET SDK: https://dotnet.microsoft.com/download  
- VS Code: https://code.visualstudio.com/  
- Visual Studio 2022: https://visualstudio.microsoft.com/downloads/  
- Docker Desktop: https://www.docker.com/products/docker-desktop/  
- GitHub CLI: https://cli.github.com/  
- Ollama: https://ollama.com/  
- LM Studio: https://lmstudio.ai/  
- Azure CLI: https://aka.ms/azcli  
- GitHub Models docs: https://docs.github.com/en/github-models/  

---

*Questions before the event? Ping us.*

Last Updated: Wednesday, August 27, 2025