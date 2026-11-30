# Learn VS Code Dev Containers: C#, Azure CLI, and Bicep

A small, working **image + Features** example with .NET 10 LTS, a one-endpoint
ASP.NET Core API, and five guided exercises. No Dockerfile, Docker Compose,
Azure account, or Azure deployment is needed.

## Get the code

Clone this repository and open it in VS Code:

```bash
git clone https://github.com/pjm4448/devcontainer-dotnet-azure-simple.git
cd devcontainer-dotnet-azure-simple
code .
```

Then proceed to **Prerequisites on the host** to get your environment set up.

## 1. The mental model

```text
Your computer (host)
  VS Code UI + Dev Containers extension + browser + Docker engine
    |
    +-- Linux development container
          Ubuntu image + .NET Feature + Azure CLI Feature (including Bicep)
          VS Code server + C# / Bicep extensions + terminals
          + optionally running API
            |
            +-- /workspaces/<folder> --> your project folder on the host

Host browser --> forwarded localhost port --> API on container port 8080
```

- An **image** is the starting filesystem and software. This example starts with
  Ubuntu 24.04, Git, common utilities, and a non-root `vscode` user.
- A **Feature** is a reusable installer with options. Here, Features add .NET 10,
  Azure CLI, and Bicep. Dev Containers builds a derived image behind the scenes;
  "no Dockerfile" does not mean "no image build."
- A **container** is a running instance of that image. VS Code connects to it,
  and new integrated terminals run **inside Linux**, not Windows.
- The project folder is **bind-mounted** from your host by default. Editing
  source changes the host files too; it is not a separate copy.
- This is a **development environment**, not a production image for the API.
  Stopping the API does not stop the development container.

### Key concepts at a glance

| Concept | Location | Persists After Rebuild? |
| --- | --- | --- |
| VS Code editor UI | Your host | Yes (always) |
| `.NET`, `az`, `bicep` tools | Inside container | No (reinstalled from Features) |
| Your source code | Host (bind-mounted) | Yes (lives on host, not in container) |
| Running API process | Inside container | No (you stop it; it doesn't auto-restart) |
| Changes to `devcontainer.json` | Your host | No (requires **Rebuild Container** to take effect) |
| Files in `/tmp` or container home | Inside container | No (destroyed on rebuild) |

## 2. Prerequisites on the host

1. Install [VS Code](https://code.visualstudio.com/).
2. Install the [Dev Containers extension](https://marketplace.visualstudio.com/items?itemName=ms-vscode-remote.remote-containers).
3. Install and start a Docker engine. On Windows, Docker Desktop with the WSL 2
   backend is a common option. Use **Linux containers**, not Windows containers.
   Check Docker Desktop's current licensing requirements for your use.
   **Ensure Docker Desktop is running before proceeding.**
4. In a **host terminal**, verify Docker is running and ready:

   ```text
   docker version
   ```

   Both Client and Server should be reported. A missing engine/pipe error or
   "daemon not running" means Docker Desktop is not running yet. Start it and
   try again.

Internet access is needed to download the image, Features, tools, extensions, and
restore dependencies. You do **not** need .NET, Azure CLI, or Bicep on the host.
C# Dev Kit has its own [licensing terms](https://code.visualstudio.com/docs/csharp/cs-dev-kit-faq).

**First container creation takes 3–5 minutes and ~2–3 GB of disk space.** The image
is cached after the first build; subsequent opens reuse it and are much faster.

## 3. Open and try the example

1. Open this folder in VS Code.
2. Run **Dev Containers: Reopen in Container** from the Command Palette.
3. Wait for image/Feature installation and the post-create restore to finish.
   The remote indicator should show **Dev Container**. The first open downloads
   tooling; subsequent opens can reuse the existing container.
4. Open a **new VS Code terminal**. From now on, all shell commands in this guide
   are **Bash commands inside the container, from the project root**, unless
   explicitly labelled otherwise. Container paths use `/`, even on a Windows host.

   ⚠️ **Important:** Check the bottom-left remote indicator. It must show **Dev Container**
   before running commands. A host terminal does not have the installed tools and will
   report "command not found".
5. Check the installed tools:

   ```bash
   dotnet --version
   az version
   bicep --version
   az bicep version
   ```

   Expect a `10.0.x` SDK, Azure CLI version details, and a Bicep version from both
   Bicep commands. Patch versions may change between builds.
6. Build and run:

   ```bash
   dotnet build src/HelloDevContainer/HelloDevContainer.csproj
   dotnet run --project src/HelloDevContainer/HelloDevContainer.csproj --launch-profile http --no-build
   ```

7. Leave that terminal running. Open VS Code's **Ports** view and use **Open in
   Browser** for **Hello Dev Container API**. Normally the host URL is
   <http://localhost:8080/>. If that host port was busy, use the actual forwarded
   address in the Ports view instead.

   **Note:** The API always listens on container port 8080 (inside Linux). The **Ports**
   view automatically forwards it to your host, usually at `localhost:8080`. If port 8080
   is busy on your host, the forwarded address will be different—always check the
   **Ports** view for the correct address.

   Expected response:

   ```json
   {"message":"Hello from the dev container!"}
   ```

8. In a **second container terminal**, verify the endpoint directly:

   ```bash
   curl --fail http://localhost:8080/
   ```

   This checks the API inside the container; the host browser also checks port
   forwarding. Press **Ctrl+C** in the running API terminal when finished.

The app intentionally uses HTTP for this local exercise so development
certificates do not distract from learning containers. No Azure service is called.

## 4. What each file does

```text
.devcontainer/
  devcontainer.json                Development environment definition
  devcontainer-lock.json           Resolved Feature versions and digests
.vscode/
  launch.json                      Named F5 debugging configuration
src/HelloDevContainer/
  HelloDevContainer.csproj          .NET 10 web project
  Program.cs                       One GET / endpoint
  Properties/launchSettings.json    Shared HTTP launch profile
infra/
  main.bicep                       Independent local compilation exercise
global.json                        Selects the .NET 10 SDK family
.gitignore                         Excludes build/generated outputs
```

### Container settings

Open [`.devcontainer/devcontainer.json`](.devcontainer/devcontainer.json).

| Setting | Why it is here |
| --- | --- |
| `name` | A friendly label in VS Code. |
| `image` | Uses `mcr.microsoft.com/devcontainers/base:ubuntu24.04` as the starting environment. |
| `features` / `dotnet:2` | Installs the .NET SDK; `version: "10.0"` selects .NET 10 rather than whichever major is newest. |
| `features` / `azure-cli:1` | Installs Azure CLI; `installBicep: true` also installs Bicep, available both directly and through `az bicep`. |
| `remoteUser` | Runs editor processes and terminals as `vscode`, not root. Feature installation itself runs during the image build. |
| `customizations.vscode.extensions` | Installs C# Dev Kit and Bicep language tooling in the remote environment. Extensions are not substitutes for the CLI tools. |
| `forwardPorts` | Asks VS Code to forward container port 8080 to your host. It does not start the API. |
| `portsAttributes` | Labels the forwarded port and notifies you when it becomes available. |
| `postCreateCommand` | Restores this specific C# project after the workspace is mounted. A failed restore appears in the creation log. |

Features can also contribute extension metadata; for example, the .NET Feature
adds the C# extension. The explicit C# Dev Kit extension supplies the project-aware
debugging experience used here.

The image's OS tag and Feature major versions (`:2` and `:1`) make the choice
explicit, but are **not immutable pins**. They receive updates, as do the selected
.NET 10 SDK and default Azure CLI/Bicep versions. Production teams may pin exact
versions or image digests for stricter reproducibility.

[`global.json`](global.json) requests SDK `10.0.100` with `latestFeature`
roll-forward: a newer stable `10.0.x` SDK is allowed, but .NET 11 and preview SDKs
are not. The project targets `net10.0`.

### Running and debugging

[`launchSettings.json`](src/HelloDevContainer/Properties/launchSettings.json)
is shared by `dotnet run` and C# Dev Kit. Its `http` profile binds to
`http://0.0.0.0:8080`: all container interfaces, not an address to type in your host
browser. **`0.0.0.0` means "all container network interfaces"—it is not a browsable address.**
Instead, open the API using the **Ports** view, which shows the actual forwarded host port
(usually `localhost:8080`). You can also use `curl http://localhost:8080` inside the container.

[`.vscode/launch.json`](.vscode/launch.json) uses C# Dev Kit's `dotnet` debugger
with the project path. It builds/launches the project without a hard-coded DLL
path or separate VS Code build task. The single launch profile is `http`.
Browser launch is disabled so opening a browser is an explicit learning step.

### Lifecycle and persistence

The simplified sequence for this example is:

1. Pull the base image and build a derived image with Features (cached when possible).
2. Create/start a container and mount your workspace.
3. Run `postCreateCommand` to restore the project.
4. Connect VS Code and prepare the remote extensions.
5. You choose when to run or debug the API.

`postCreateCommand` runs once per newly created container, including a rebuild,
not every time you attach. It is for project setup. Other lifecycle hooks include
`postStartCommand` (each container start) and `postAttachCommand` (each editor
attachment); neither is needed here.

| Action | Result |
| --- | --- |
| Edit source | Immediately updates the bind-mounted host file; rebuild/restart the app to run the new code. |
| Reopen the folder in the existing container | Reuses the environment; does not reinstall Features or rerun post-create. |
| Change container settings, then **Dev Containers: Rebuild Container** | Recreates the environment from the definition; may reuse cached image layers. |
| Install a tool manually in a terminal | Usually survives a restart, but is lost when that container is replaced. Add tooling to the definition instead. |
| Rebuild after saving source in the workspace | Keeps the source because it lives on the host, not in the disposable container filesystem. |

Some folders may be mounted by VS Code or image metadata. Do not assume every
path outside the workspace is disposable; the exercise below uses `/tmp`.

No Azure credentials or host Docker socket are mounted by this configuration.
There is no automatic login. If you later choose to run `az login`, CLI state in
the container's unmounted home directory is lost when that container is replaced.
Keep credentials out of the workspace. Use **Dev Containers: Reopen Folder
Locally** to return to host development.

## 5. Five guided exercises

Do these in order after the quick start. They need no Azure subscription and
create no cloud resources.

### Exercise 1: Explore your development environment

**Goal:** Know which machine is executing your commands.

1. Confirm the bottom-left remote indicator says **Dev Container**.
2. In the **container terminal**, run:

   ```bash
   pwd
   whoami
   cat /etc/os-release
   command -v dotnet az bicep
   dotnet --version
   az version
   bicep --version
   az bicep version
   ```

3. Match the results to the configuration: Ubuntu and `vscode` come from the
   image; .NET comes from its Feature; Azure CLI and Bicep come from the Azure
   CLI Feature.

**Expected:** A Linux workspace path, user `vscode`, Ubuntu 24.04, resolvable CLI
paths, and a .NET `10.0.x` SDK. A host terminal may show different tools or none:
checking it does not verify the container.

**Cleanup:** None; these commands only inspect the environment.

### Exercise 2: Run, edit, and observe the API

**Goal:** Connect source files, an application process, and port forwarding.

**Note:** The API does not start automatically. You must manually run it with `dotnet run`
in a container terminal. After stopping it (Ctrl+C), it will not restart unless you run the
command again.

1. Run the app in a **container terminal**:

   ```bash
   dotnet run --project src/HelloDevContainer/HelloDevContainer.csproj --launch-profile http
   ```

2. Open the API via the **Ports** view in your host browser. Confirm the original
   JSON greeting.
3. Change the `message` value in
   [`Program.cs`](src/HelloDevContainer/Program.cs) to `"I changed this inside VS Code!"`
   and save. Refresh the browser **before** restarting.
4. The old greeting remains: plain `dotnet run` does not watch your source.
   Press **Ctrl+C**, rerun the same command (which rebuilds), and refresh again.

**Expected:** The response is now
`{"message":"I changed this inside VS Code!"}`. Source edits persist on the host;
the application must still load the newly compiled code. The API listens on
container port 8080 even if VS Code selects a different forwarded host port.

**Cleanup:** Stop the app, restore `"Hello from the dev container!"`, and save.

### Exercise 3: Debug a request

**Goal:** Pause inside the container's C# process from your local editor.

1. Stop any manually running API first.
2. Open [`Program.cs`](src/HelloDevContainer/Program.cs). Place a breakpoint on
   the `return Results.Ok(new { message });` line.
3. Open **Run and Debug**, select **Debug HelloDevContainer**, and press **F5**.
   Wait for C# Dev Kit to finish loading the project if necessary.
4. Open/refresh the API in your host browser using the **Ports** view.
5. When the breakpoint hits, inspect `message` in **Variables** or hover over it.
   Use **Step Over (F10)**, then **Continue (F5)** if the process is still paused.

**Expected:** The breakpoint is hit only when a request reaches the endpoint,
and `message` contains `"Hello from the dev container!"`. The browser waits while
its request is paused, then receives the JSON after you continue.

**Cleanup:** Stop debugging with **Shift+F5** and remove the breakpoint. Do not
leave a second API process running on port 8080.

### Exercise 4: Compile and change Bicep without Azure

**Goal:** Use the installed infrastructure tooling without deploying anything.

1. Open [`infra/main.bicep`](infra/main.bicep). It describes a storage account,
   with HTTPS/TLS 1.2, no public blobs, no shared-key access, and public network
   access disabled. It is **independent of the C# API**.
2. In a **container terminal**, compile it:

   ```bash
   az bicep build --file infra/main.bicep
   ```

3. Open the generated `infra/main.json` in Explorer. Find
   `"purpose": "devcontainer-learning"` under the storage resource's tags.
4. Change the Bicep tag value to `'my-first-bicep-change'`, save, and compile
   again. Reopen or refresh the generated JSON and find the changed value.

**Expected:** The command succeeds and the generated ARM template contains the
new tag. Bicep's resource group expressions are emitted into the template; they
do not require an actual resource group to compile. No resources are created,
no login is required, and no Azure resource charges result. Compilation is not
a deployment or a live Azure permissions/policy/availability check.

**Cleanup:** Restore the tag to `'devcontainer-learning'`, save, and recompile.
The generated file is ignored by Git; optionally remove only that file:

```bash
rm infra/main.json
```

### Exercise 5: Rebuild and see what persists

**Goal:** Distinguish your mounted source from disposable container state.

1. Stop the API/debugger and save all edits.
2. In a **container terminal at the project root**, create two exercise files:

   ```bash
   printf 'workspace file\n' > .devcontainer-learning-scratch.txt
   printf 'container-only file\n' > /tmp/devcontainer-learning-scratch.txt
   ```

3. Run **Dev Containers: Rebuild Container** in the Command Palette. This replaces
   the current development container; a simple window reload is not equivalent.
4. In a **new container terminal at the project root**, run:

   ```bash
   cat .devcontainer-learning-scratch.txt
   if test -e /tmp/devcontainer-learning-scratch.txt; then
     echo "Unexpected: scratch file remains; check that the container was rebuilt."
   else
     echo "Expected: container-only scratch file is gone."
   fi
   dotnet --version
   az bicep version
   dotnet build src/HelloDevContainer/HelloDevContainer.csproj --no-restore
   ```

**Expected:** The workspace file still contains `workspace file`; the `/tmp`
file is gone. The tools are installed again from the image/Features, and the
build works after the post-create restore. A cached image does not preserve the
old container's writable `/tmp` filesystem.

**Cleanup:** Remove only the two exercise files (the second is normally gone):

```bash
rm .devcontainer-learning-scratch.txt
rm -f /tmp/devcontainer-learning-scratch.txt
```

## 6. Next steps after completing the exercises

This tutorial teaches Dev Containers, .NET, and infrastructure basics locally.
After you finish the five exercises, here are realistic ways to build on what
you've learned:

### Write a production Dockerfile for the API

The Dev Container image is for development. To run the API in production or share
it as a standalone container, write a **multi-stage Dockerfile** that:

- Builds the .NET project with the SDK (similar to the `dotnet build` you do in
  Exercise 2)
- Publishes to a runtime-only base image (smaller, no SDK or dev tools)
- Exposes port 8080

This directly extends what you learn here: understanding how container images are
built in layers, what a base image is, and how Features are reusable installers.

### Deploy the Bicep template to Azure

Exercise 4 shows Bicep compilation locally. To see your infrastructure deploy:

1. Create or use an existing Azure subscription.
2. Run `az login` inside the container to authenticate.
3. Create a resource group: `az group create --name <name> --location <region>`.
4. Deploy the template: `az deployment group create --resource-group <name> --template-file infra/main.json`.

This validates the infrastructure you designed, though it incurs Azure costs. See
[Azure CLI deployment](https://learn.microsoft.com/cli/azure/deployment/group) for
details.

### Share the Dev Container configuration with your team

Commit [`.devcontainer/devcontainer.json`](.devcontainer/devcontainer.json) to
your repository. When teammates clone the repository and open it in VS Code, they
can run **Dev Containers: Reopen in Container** to get the same development
environment—same .NET version, same tools, same extensions—without manual setup.

This is a core Dev Containers use case: **reproducible development environments
across team members and CI/CD pipelines**.

### Extend the Dev Container with more Features

The [Dev Containers Features marketplace](https://containers.dev/features) includes
hundreds of reusable installers. You can add, for example:

- `github-cli` to use `gh` commands
- `python` for a Python runtime
- `docker-in-docker` to run containers from inside the container

Edit `devcontainer.json`, add the Feature with its options, and run
**Dev Containers: Rebuild Container** to see it installed.

## 7. Troubleshooting

### Common mistakes to avoid

- **Running `dotnet run` in a host terminal instead of a container terminal:** The host does not have .NET installed. Check the remote indicator—it must show **Dev Container**.
- **Trying to browse to `0.0.0.0:8080`:** This is not a valid host URL. Use the **Ports** view to open the browser, or manually browse to the forwarded address (usually `localhost:8080`).
- **Expecting auto-reload of the API:** Plain `dotnet run` does not watch for changes. After editing source, press **Ctrl+C** to stop it, then rerun the command to rebuild and restart.
- **Multiple APIs fighting for port 8080:** Always stop the previous API process before starting a new one, or run them in separate containers.
- **Configuration changes not taking effect:** A window reload or reopen is not enough. Use **Dev Containers: Rebuild Container** to recreate the environment.

### Troubleshooting table

| Symptom | Check |
| --- | --- |
| Cannot connect to Docker / missing Linux engine pipe | Start Docker Desktop on the host and select Linux containers. Check `docker version` in a host terminal. |
| Container creation hangs or is slow | First container creation downloads and builds the image; this can take several minutes. If the **Dev Containers: Show Container Log** shows progress (pulling, installing, running post-create), wait. If truly stuck for over 10 minutes, check Docker logs. If a build fails, rebuild after fixing the issue. |
| Downloads or restore fail | Check internet/proxy access; inspect **Dev Containers: Show Container Log**. After fixing restore access, rerun the documented build. Do not ignore a failed post-create command. |
| `dotnet`, `az`, or `bicep` is missing | Check the remote indicator and open a new container terminal. Inspect the creation log; rebuild after fixing Feature configuration. |
| Cannot find `az bicep version` | This command uses the Azure CLI's Bicep plugin; `bicep --version` uses the Bicep CLI binary. Run both; each reports different details. If only one works, check the creation log for Feature installation issues and rebuild. |
| `dotnet build` or `dotnet run` fails with "command not found" | Confirm you are in a **container terminal**, not a host terminal. The remote indicator should show **Dev Container**. Host terminals do not have the installed tools. |
| Changes to devcontainer.json don't take effect | A simple window reload does not apply configuration changes. Use **Dev Containers: Rebuild Container** in the Command Palette to recreate the environment. |
| Container configuration change seems ignored | Use **Dev Containers: Rebuild Container**, not just reload/reopen. |
| Extensions not loading or C# debugger unavailable | The Dev Container has its own VS Code server and extensions. Confirm C# Dev Kit is installed **inside the container** (check the Extensions view remote filter), not just on the host. If missing, install it. Allow project loading/indexing to complete before debugging. |
| Browser cannot connect | Start the API, check its listening output, then use the Ports view's actual forwarded address. Do not browse to `0.0.0.0`. |
| Port already in use inside container | Stop the API terminal with Ctrl+C or its debug session with Shift+F5 before launching another. Do not stop unrelated processes. |
| Host port 8080 is busy | Use the alternate local port shown in Ports, or **Change Local Address Port** there. Container curl still uses 8080. |
| F5 configuration is unavailable or breakpoint is unbound | Check C# Dev Kit is installed/enabled **in the container**, allow project loading/build to complete, and select **Debug HelloDevContainer**. |
| Browser appears hung during debugging | A paused request cannot finish until you continue the debugger. |
| Bicep compilation fails with an error | Check the Bicep file syntax and Azure resource schema. Bicep does not require Azure login or a live resource group to compile; most errors are syntax or schema issues. Run `az bicep build --file infra/main.bicep` and inspect the error message carefully. |
| Git history is missing or unexpected | The workspace is bind-mounted from your host. If you open a different folder, it has its own Git history (or none). Ensure you opened the correct folder with the `.git` directory. |

## Official references

- [Create a Dev Container](https://code.visualstudio.com/docs/devcontainers/create-dev-container)
- [Dev Container configuration reference](https://containers.dev/implementors/json_reference/)
- [Dev Container Features](https://containers.dev/features)
- [.NET Feature options](https://github.com/devcontainers/features/tree/main/src/dotnet)
- [Azure CLI Feature options (including Bicep)](https://github.com/devcontainers/features/tree/main/src/azure-cli)
- [C# debugging configuration](https://code.visualstudio.com/docs/csharp/debugger-settings)
- [Bicep CLI commands](https://learn.microsoft.com/azure/azure-resource-manager/bicep/bicep-cli)
