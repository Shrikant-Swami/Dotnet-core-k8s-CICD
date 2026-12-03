# .NET Core Web Application — Docker, Kubernetes & CI/CD Pipeline

An end-to-end cloud-native **.NET Core** web application demonstrating modern web development, **Docker** containerization, **Kubernetes** orchestration (via Docker Desktop), and automated **CI/CD workflows** using **GitHub Actions**.

---

## Tech Stack & Skills Highlighted
* **Application Development:** C#, .NET Core / ASP.NET Core
* **Containerization:** Docker, Multi-stage Dockerfiles
* **Orchestration:** Kubernetes (Deployments, Services, YAML Manifests on Docker Desktop)
* **CI/CD Automation:** GitHub Actions (Automated builds, container image packaging, and registry pushes)

---

## Architecture & CI/CD Workflow

```text
Code Push (main branch)
       │
       ▼
GitHub Actions CI/CD (.github/workflows)
       │
       ├──► Restore & Build .NET Core Application
       ├──► Build Docker Image
       └──► Push Image to Container Registry
                  │
                  ▼
Kubernetes Cluster (Docker Desktop - /k8s)
       │
       ├──► Kubernetes Deployment (Manages Application Pods)
       └──► Kubernetes Service (Exposes Web Application)
