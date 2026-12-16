# Smart Disaster Rescue System

A beginner-friendly DSA semester project using a C++ backend and a C# Windows Forms desktop GUI.

## Technology
- C++: data structures, algorithms and text-file storage.
- C# Windows Forms: graphical user interface.
- .NET 10 Windows Forms.
- MinGW g++: compile the C++ backend.
- No database is required.

## Project structure

```text
Smart_Disaster_Rescue/
|
|-- main.cpp
|-- victims.txt
|-- teams.txt
|-- history.txt
|
|-- DisasterRescueGUI/
    |-- Form1.cs
    |-- Form1.Designer.cs
    |-- Program.cs
    |-- BackendService.cs
    |-- DisasterRescueGUI.csproj
    |-- DisasterBackend.exe
```

## Run the project

Open the repository root folder in VS Code.

### 1. Compile the C++ backend

Run this command from the repository root:

```powershell
g++ main.cpp -o .\DisasterRescueGUI\DisasterBackend.exe
```

### 2. Start the C# Windows Forms application

```powershell
cd DisasterRescueGUI
dotnet run
```

The C++ backend reads and writes `victims.txt`, `teams.txt` and `history.txt` in the repository root folder. The C# application communicates with the backend through `BackendService.cs`. The GUI does not directly edit these data files.

## GUI modules

1. **Dashboard** — totals for victims, pending cases, registered teams, assigned cases and rescued cases.
2. **Victim Management** — register, search, update and delete victim records. A victim cannot be deleted while a rescue team is assigned.
3. **Rescue Team Management** — register, update and delete rescue teams. A busy team cannot be deleted until its assigned rescue is completed.
4. **Emergency Priority Queue** — view pending emergency records in the C++ heap array. The heap root contains the highest-priority item.
5. **Emergency Monitoring** — view live pending, high-priority, assigned and rescued counts, and filter victim records by status or severity.
6. **Rescue Operations** — assign an available team to a pending victim and mark an assigned victim as rescued.
7. **Route Finder (BFS)** — select two of the five locations and find a path through the graph.
8. **Operation History** — view the latest recorded operations.
9. **Statistics** — display total, pending, assigned and rescued victims, plus registered teams.

## DSA concepts used

- **Singly Linked List:** stores victims and rescue teams.
- **Manual Circular Queue:** used by Breadth First Search.
- **Manual Stack:** stores operation history.
- **Manual Binary Heap Priority Queue:** prioritizes emergency cases by severity; earlier entries win when severity is equal.
- **Graph using an adjacency matrix:** represents connections among five fixed locations.
- **Breadth First Search (BFS):** finds a route with the fewest graph edges.
- **File Handling:** saves and restores victims, teams and operation history.

The project uses manually implemented Queue, Stack and Priority Queue structures in C++; it does not rely on the STL queue or stack containers.

## Backend command protocol

The GUI sends one text command to the C++ executable for each operation. The backend loads the text files, processes the command, saves changes when required, and returns a response.

| Command | Purpose |
|---|---|
| `ADD_VICTIM|id|name|age|locationIndex|severity` | Register a victim |
| `LIST_VICTIMS` | Display victims |
| `SEARCH_VICTIM|id` | Search for a victim |
| `EDIT_VICTIM|id|name|age|locationIndex|severity` | Update victim details |
| `DELETE_VICTIM|id` | Delete a victim unless a team is currently assigned |
| `ADD_TEAM|id|name|type` | Register a rescue team |
| `LIST_TEAMS` | Display rescue teams |
| `EDIT_TEAM|id|name|type` | Update rescue team details |
| `DELETE_TEAM|id` | Delete an available rescue team |
| `ASSIGN_TEAM|victimId` | Assign an available team |
| `COMPLETE_RESCUE|victimId` | Complete a rescue |
| `LIST_QUEUE` | Display the emergency heap |
| `FIND_ROUTE|startIndex|destinationIndex` | Find a BFS route |
| `HISTORY` | Display operation history |
| `STATS` | Return victim statistics |

### Location indexes

| Index | Location |
|---:|---|
| 0 | Hospital |
| 1 | Residential Area |
| 2 | School |
| 3 | Market |
| 4 | Rescue Station |

### Severity values

| Value | Severity |
|---:|---|
| 1 | Low |
| 2 | Medium |
| 3 | High |

## Current project scope and limitations

- This is an educational rescue-management simulation, not a live emergency dispatch service.
- The graph contains five predefined locations and fixed connections. BFS minimizes the number of edges; it does not calculate real road distance or traffic time.
- Data is stored in local text files; there is no database or multi-user synchronization.
- Team assignment selects the first available team in the linked list.
- Victim and team records can be registered, edited and deleted with safety checks. Assigned victims and busy rescue teams cannot be deleted.
