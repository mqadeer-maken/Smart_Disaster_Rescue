
#include <iostream>
#include <string>
#include <fstream>
using namespace std;

const int MAX = 500;
const int LOCATIONS = 5;

// ---------------- LOCATIONS ----------------

string locations[LOCATIONS] =
{
    "Hospital",
    "Residential Area",
    "School",
    "Market",
    "Rescue Station"
};

int graph[LOCATIONS][LOCATIONS] =
{
    {0, 1, 1, 0, 1},
    {1, 0, 1, 1, 0},
    {1, 1, 0, 1, 1},
    {0, 1, 1, 0, 1},
    {1, 0, 1, 1, 0}
};

// ---------------- VICTIM LINKED LIST ----------------

struct Victim
{
    int id;
    string name;
    int age;
    int location;
    int severity;
    string status;
    int teamID;
    Victim* next;
};

Victim* victimHead = NULL;

// ---------------- TEAM LINKED LIST ----------------

struct Team
{
    int id;
    string name;
    string type;
    bool available;
    Team* next;
};

Team* teamHead = NULL;

// ---------------- MANUAL QUEUE ----------------

class Queue
{
public:
    int arr[MAX];
    int front, rear, count;

    Queue()
    {
        front = 0;
        rear = -1;
        count = 0;
    }

    void enqueue(int value)
    {
        if(count == MAX)
            return;

        rear = (rear + 1) % MAX;
        arr[rear] = value;
        count++;
    }

    int dequeue()
    {
        if(count == 0)
            return -1;

        int value = arr[front];
        front = (front + 1) % MAX;
        count--;

        return value;
    }

    bool empty()
    {
        return count == 0;
    }
};

// ---------------- MANUAL STACK ----------------

class Stack
{
public:
    string arr[MAX];
    int top;

    Stack()
    {
        top = -1;
    }

    void push(string value)
    {
        if(top == MAX - 1)
            return;

        top++;
        arr[top] = value;
    }
};

Stack history;

// ---------------- MANUAL PRIORITY QUEUE ----------------

struct Emergency
{
    int victimID;
    int severity;
    int order;
};

class PriorityQueue
{
public:
    Emergency arr[MAX];
    int size;
    int counter;

    PriorityQueue()
    {
        size = 0;
        counter = 0;
    }

    bool higher(Emergency a, Emergency b)
    {
        if(a.severity > b.severity)
            return true;

        if(a.severity == b.severity && a.order < b.order)
            return true;

        return false;
    }

    void push(int id, int severity)
    {
        if(size == MAX)
            return;

        Emergency e;
        e.victimID = id;
        e.severity = severity;
        e.order = counter++;

        int i = size;
        arr[i] = e;
        size++;

        while(i > 0)
        {
            int parent = (i - 1) / 2;

            if(higher(arr[i], arr[parent]))
            {
                Emergency temp = arr[i];
                arr[i] = arr[parent];
                arr[parent] = temp;
                i = parent;
            }
            else
                break;
        }
    }

    Emergency pop()
    {
        Emergency result = arr[0];

        arr[0] = arr[size - 1];
        size--;

        int i = 0;

        while(true)
        {
            int left = 2 * i + 1;
            int right = 2 * i + 2;
            int best = i;

            if(left < size && higher(arr[left], arr[best]))
                best = left;

            if(right < size && higher(arr[right], arr[best]))
                best = right;

            if(best == i)
                break;

            Emergency temp = arr[i];
            arr[i] = arr[best];
            arr[best] = temp;

            i = best;
        }

        return result;
    }

    bool empty()
    {
        return size == 0;
    }
};

PriorityQueue emergencyQueue;

// ---------------- SIMPLE INTEGER CONVERSION ----------------

int stringToInt(string text)
{
    int number = 0;
    int sign = 1;
    int start = 0;

    if(text.length() == 0)
        return 0;

    if(text[0] == '-')
    {
        sign = -1;
        start = 1;
    }

    for(int i = start; i < text.length(); i++)
    {
        if(text[i] < '0' || text[i] > '9')
            return 0;

        number = number * 10 + (text[i] - '0');
    }

    return number * sign;
}

// ---------------- COMMAND FIELD SPLITTER ----------------

int splitCommand(string line, string fields[], int maxFields)
{
    int count = 0;
    string current = "";

    for(int i = 0; i <= line.length(); i++)
    {
        if(i == line.length() || line[i] == '|')
        {
            if(count < maxFields)
            {
                fields[count] = current;
                count++;
            }

            current = "";
        }
        else
        {
            current += line[i];
        }
    }

    return count;
}

// ---------------- FIND VICTIM ----------------

Victim* findVictim(int id)
{
    Victim* current = victimHead;

    while(current != NULL)
    {
        if(current->id == id)
            return current;

        current = current->next;
    }

    return NULL;
}

// ---------------- FIND TEAM ----------------

Team* findTeam(int id)
{
    Team* current = teamHead;

    while(current != NULL)
    {
        if(current->id == id)
            return current;

        current = current->next;
    }

    return NULL;
}

// Rebuild the priority queue after victim changes
void rebuildEmergencyQueue()
{
    emergencyQueue.front = 0;
    emergencyQueue.rear = -1;
    emergencyQueue.count = 0;
    emergencyQueue.size = 0;
    emergencyQueue.counter = 0;

    Victim* current = victimHead;

    while(current != NULL)
    {
        if(current->status == "Pending")
            emergencyQueue.push(current->id, current->severity);

        current = current->next;
    }
}

// ---------------- SAVE DATA ----------------

void saveData()
{
    ofstream file("victims.txt");

    Victim* v = victimHead;

    while(v != NULL)
    {
        file << v->id << endl;
        file << v->name << endl;
        file << v->age << endl;
        file << v->location << endl;
        file << v->severity << endl;
        file << v->status << endl;
        file << v->teamID << endl;

        v = v->next;
    }

    file.close();

    ofstream teamFile("teams.txt");

    Team* t = teamHead;

    while(t != NULL)
    {
        teamFile << t->id << endl;
        teamFile << t->name << endl;
        teamFile << t->type << endl;
        teamFile << t->available << endl;

        t = t->next;
    }

    teamFile.close();

    ofstream historyFile("history.txt");

    for(int i = history.top; i >= 0; i--)
        historyFile << history.arr[i] << endl;

    historyFile.close();
}

// ---------------- LOAD DATA ----------------

void loadData()
{
    ifstream file("victims.txt");
    string line;

    while(getline(file, line))
    {
        if(line == "")
            continue;

        string idLine = line;
        string nameLine, ageLine, locationLine;
        string severityLine, statusLine, teamLine;

        if(!getline(file, nameLine)) break;
        if(!getline(file, ageLine)) break;
        if(!getline(file, locationLine)) break;
        if(!getline(file, severityLine)) break;
        if(!getline(file, statusLine)) break;
        if(!getline(file, teamLine)) break;

        Victim* v = new Victim;

        v->id = stringToInt(idLine);
        v->name = nameLine;
        v->age = stringToInt(ageLine);
        v->location = stringToInt(locationLine);
        v->severity = stringToInt(severityLine);
        v->status = statusLine;
        v->teamID = stringToInt(teamLine);

        v->next = victimHead;
        victimHead = v;

        if(v->status == "Pending")
            emergencyQueue.push(v->id, v->severity);
    }

    file.close();

    ifstream teamFile("teams.txt");

    while(getline(teamFile, line))
    {
        if(line == "")
            continue;

        string idLine = line;
        string nameLine, typeLine, availableLine;

        if(!getline(teamFile, nameLine)) break;
        if(!getline(teamFile, typeLine)) break;
        if(!getline(teamFile, availableLine)) break;

        Team* t = new Team;

        t->id = stringToInt(idLine);
        t->name = nameLine;
        t->type = typeLine;
        t->available = (stringToInt(availableLine) == 1);

        t->next = teamHead;
        teamHead = t;
    }

    teamFile.close();

    ifstream historyFile("history.txt");

    string historyRecords[MAX];
    int historyCount = 0;

    while(getline(historyFile, line))
    {
        if(historyCount < MAX)
        {
            historyRecords[historyCount] = line;
            historyCount++;
        }
    }

    historyFile.close();

    // Restore history in its original stack order
    for(int i = historyCount - 1; i >= 0; i--)
        history.push(historyRecords[i]);
}

// ---------------- REGISTER VICTIM ----------------

void registerVictim(string fields[], int count)
{
    if(count != 6)
    {
        cout << "ERR|Invalid victim information";
        return;
    }

    int id = stringToInt(fields[1]);
    int age = stringToInt(fields[3]);
    int location = stringToInt(fields[4]);
    int severity = stringToInt(fields[5]);

    string name = fields[2];

    if(id <= 0 || age < 0 || age > 120 ||
       location < 0 || location >= LOCATIONS ||
       severity < 1 || severity > 3 || name == "")
    {
        cout << "ERR|Invalid victim details";
        return;
    }

    if(findVictim(id) != NULL)
    {
        cout << "ERR|Victim ID already exists";
        return;
    }

    Victim* v = new Victim;

    v->id = id;
    v->name = name;
    v->age = age;
    v->location = location;
    v->severity = severity;
    v->status = "Pending";
    v->teamID = -1;

    v->next = victimHead;
    victimHead = v;

    emergencyQueue.push(v->id, v->severity);

    history.push("Victim registered: " + v->name);

    saveData();

    cout << "OK|Victim registered successfully";
}

// ---------------- EDIT VICTIM ----------------

void editVictim(string fields[], int count)
{
    if(count != 6)
    {
        cout << "ERR|Invalid victim information";
        return;
    }

    int id = stringToInt(fields[1]);
    int age = stringToInt(fields[3]);
    int location = stringToInt(fields[4]);
    int severity = stringToInt(fields[5]);
    string name = fields[2];

    Victim* v = findVictim(id);

    if(v == NULL)
    {
        cout << "ERR|Victim not found";
        return;
    }

    if(name == "" || age < 0 || age > 120 ||
       location < 0 || location >= LOCATIONS ||
       severity < 1 || severity > 3)
    {
        cout << "ERR|Invalid victim details";
        return;
    }

    v->name = name;
    v->age = age;
    v->location = location;
    v->severity = severity;

    if(v->status == "Pending")
        rebuildEmergencyQueue();

    history.push("Victim record updated: " + v->name);
    saveData();

    cout << "OK|Victim record updated successfully";
}

// ---------------- DELETE VICTIM ----------------

void deleteVictim(string fields[], int count)
{
    if(count != 2)
    {
        cout << "ERR|Invalid victim ID";
        return;
    }

    int id = stringToInt(fields[1]);
    Victim* current = victimHead;
    Victim* previous = NULL;

    while(current != NULL && current->id != id)
    {
        previous = current;
        current = current->next;
    }

    if(current == NULL)
    {
        cout << "ERR|Victim not found";
        return;
    }

    if(current->status == "Assigned")
    {
        cout << "ERR|Cannot delete a victim while a rescue team is assigned";
        return;
    }

    if(previous == NULL)
        victimHead = current->next;
    else
        previous->next = current->next;

    string deletedName = current->name;
    delete current;

    rebuildEmergencyQueue();
    history.push("Victim record deleted: " + deletedName);
    saveData();

    cout << "OK|Victim deleted successfully";
}

// ---------------- DISPLAY VICTIMS ----------------

void displayVictims()
{
    Victim* current = victimHead;

    while(current != NULL)
    {
        cout << "VICTIM|"
             << current->id << "|"
             << current->name << "|"
             << current->age << "|"
             << current->location << "|"
             << current->severity << "|"
             << current->status << "|"
             << current->teamID << endl;

        current = current->next;
    }

    cout << "END";
}

// ---------------- SEARCH VICTIM ----------------

void searchVictim(string fields[], int count)
{
    if(count != 2)
    {
        cout << "ERR|Invalid victim ID";
        return;
    }

    int id = stringToInt(fields[1]);
    Victim* v = findVictim(id);

    if(v == NULL)
    {
        cout << "ERR|Victim not found";
        return;
    }

    cout << "VICTIM|"
         << v->id << "|"
         << v->name << "|"
         << v->age << "|"
         << v->location << "|"
         << v->severity << "|"
         << v->status << "|"
         << v->teamID;
}

// ---------------- REGISTER TEAM ----------------

void registerTeam(string fields[], int count)
{
    if(count != 4)
    {
        cout << "ERR|Invalid team information";
        return;
    }

    int id = stringToInt(fields[1]);
    string name = fields[2];
    string type = fields[3];

    if(id <= 0 || name == "" || type == "")
    {
        cout << "ERR|Invalid team details";
        return;
    }

    if(findTeam(id) != NULL)
    {
        cout << "ERR|Team ID already exists";
        return;
    }

    Team* t = new Team;

    t->id = id;
    t->name = name;
    t->type = type;
    t->available = true;

    t->next = teamHead;
    teamHead = t;

    history.push("Rescue team registered: " + t->name);

    saveData();

    cout << "OK|Team registered successfully";
}

// ---------------- EDIT TEAM ----------------

void editTeam(string fields[], int count)
{
    if(count != 4)
    {
        cout << "ERR|Invalid team information";
        return;
    }

    int id = stringToInt(fields[1]);
    string name = fields[2];
    string type = fields[3];

    Team* t = findTeam(id);

    if(t == NULL)
    {
        cout << "ERR|Team not found";
        return;
    }

    if(name == "" || type == "")
    {
        cout << "ERR|Invalid team details";
        return;
    }

    t->name = name;
    t->type = type;

    history.push("Rescue team record updated: " + t->name);
    saveData();

    cout << "OK|Rescue team updated successfully";
}

// ---------------- DELETE TEAM ----------------

void deleteTeam(string fields[], int count)
{
    if(count != 2)
    {
        cout << "ERR|Invalid team ID";
        return;
    }

    int id = stringToInt(fields[1]);
    Team* current = teamHead;
    Team* previous = NULL;

    while(current != NULL && current->id != id)
    {
        previous = current;
        current = current->next;
    }

    if(current == NULL)
    {
        cout << "ERR|Team not found";
        return;
    }

    if(!current->available)
    {
        cout << "ERR|Cannot delete a busy team. Complete its assigned rescue first";
        return;
    }

    if(previous == NULL)
        teamHead = current->next;
    else
        previous->next = current->next;

    string deletedName = current->name;
    delete current;

    history.push("Rescue team deleted: " + deletedName);
    saveData();

    cout << "OK|Rescue team deleted successfully";
}

// ---------------- DISPLAY TEAMS ----------------

void displayTeams()
{
    Team* current = teamHead;

    while(current != NULL)
    {
        cout << "TEAM|"
             << current->id << "|"
             << current->name << "|"
             << current->type << "|"
             << current->available << endl;

        current = current->next;
    }

    cout << "END";
}

// ---------------- ASSIGN TEAM ----------------

void assignTeam(string fields[], int count)
{
    if(count != 2)
    {
        cout << "ERR|Invalid victim ID";
        return;
    }

    int victimID = stringToInt(fields[1]);

    Victim* v = findVictim(victimID);

    if(v == NULL)
    {
        cout << "ERR|Victim not found";
        return;
    }

    if(v->status != "Pending")
    {
        cout << "ERR|Victim is not pending";
        return;
    }

    Team* t = teamHead;

    while(t != NULL && !t->available)
        t = t->next;

    if(t == NULL)
    {
        cout << "ERR|No available rescue team";
        return;
    }

    t->available = false;
    v->teamID = t->id;
    v->status = "Assigned";

    history.push("Team assigned to victim ID: " + fields[1]);

    saveData();

    cout << "OK|Team assigned successfully";
}

// ---------------- COMPLETE RESCUE ----------------

void completeRescue(string fields[], int count)
{
    if(count != 2)
    {
        cout << "ERR|Invalid victim ID";
        return;
    }

    int id = stringToInt(fields[1]);

    Victim* v = findVictim(id);

    if(v == NULL)
    {
        cout << "ERR|Victim not found";
        return;
    }

    if(v->status != "Assigned")
    {
        cout << "ERR|No team assigned to this victim";
        return;
    }

    Team* t = findTeam(v->teamID);

    if(t != NULL)
        t->available = true;

    v->status = "Rescued";

    history.push("Rescue completed for victim ID: " + fields[1]);

    saveData();

    cout << "OK|Rescue completed successfully";
}

// ---------------- EMERGENCY QUEUE ----------------

void displayEmergencyQueue()
{
    for(int i = 0; i < emergencyQueue.size; i++)
    {
        cout << "EMERGENCY|"
             << emergencyQueue.arr[i].victimID << "|"
             << emergencyQueue.arr[i].severity << endl;
    }

    cout << "END";
}

// ---------------- BFS ROUTE ----------------

void findRoute(string fields[], int count)
{
    if(count != 3)
    {
        cout << "ERR|Invalid route information";
        return;
    }

    int start = stringToInt(fields[1]);
    int destination = stringToInt(fields[2]);

    if(start < 0 || start >= LOCATIONS ||
       destination < 0 || destination >= LOCATIONS)
    {
        cout << "ERR|Invalid location";
        return;
    }

    int visited[LOCATIONS] = {0};
    int parent[LOCATIONS];

    for(int i = 0; i < LOCATIONS; i++)
        parent[i] = -1;

    Queue q;

    q.enqueue(start);
    visited[start] = 1;

    while(!q.empty())
    {
        int current = q.dequeue();

        for(int i = 0; i < LOCATIONS; i++)
        {
            if(graph[current][i] == 1 && visited[i] == 0)
            {
                visited[i] = 1;
                parent[i] = current;
                q.enqueue(i);
            }
        }
    }

    if(visited[destination] == 0)
    {
        cout << "ERR|No route found";
        return;
    }

    int route[LOCATIONS];
    int routeCount = 0;
    int current = destination;

    while(current != -1)
    {
        route[routeCount] = current;
        routeCount++;
        current = parent[current];
    }

    cout << "ROUTE|";

    for(int i = routeCount - 1; i >= 0; i--)
    {
        cout << locations[route[i]];

        if(i != 0)
            cout << " -> ";
    }
}

// ---------------- HISTORY ----------------

void showHistory()
{
    for(int i = history.top; i >= 0; i--)
        cout << "HISTORY|" << history.arr[i] << endl;

    cout << "END";
}

// ---------------- STATISTICS ----------------

void statistics()
{
    int total = 0;
    int pending = 0;
    int assigned = 0;
    int rescued = 0;

    Victim* current = victimHead;

    while(current != NULL)
    {
        total++;

        if(current->status == "Pending")
            pending++;

        if(current->status == "Assigned")
            assigned++;

        if(current->status == "Rescued")
            rescued++;

        current = current->next;
    }

    cout << "STATS|"
         << total << "|"
         << pending << "|"
         << assigned << "|"
         << rescued;
}

// ---------------- COMMAND PROCESSING ----------------

void processCommand(string commandLine)
{
    string fields[10];

    int count = splitCommand(commandLine, fields, 10);

    if(count == 0)
    {
        cout << "ERR|Empty command";
        return;
    }

    if(fields[0] == "ADD_VICTIM")
        registerVictim(fields, count);

    else if(fields[0] == "LIST_VICTIMS")
        displayVictims();

    else if(fields[0] == "SEARCH_VICTIM")
        searchVictim(fields, count);

    else if(fields[0] == "EDIT_VICTIM")
        editVictim(fields, count);

    else if(fields[0] == "DELETE_VICTIM")
        deleteVictim(fields, count);

    else if(fields[0] == "ADD_TEAM")
        registerTeam(fields, count);

    else if(fields[0] == "LIST_TEAMS")
        displayTeams();

    else if(fields[0] == "EDIT_TEAM")
        editTeam(fields, count);

    else if(fields[0] == "DELETE_TEAM")
        deleteTeam(fields, count);

    else if(fields[0] == "ASSIGN_TEAM")
        assignTeam(fields, count);

    else if(fields[0] == "COMPLETE_RESCUE")
        completeRescue(fields, count);

    else if(fields[0] == "LIST_QUEUE")
        displayEmergencyQueue();

    else if(fields[0] == "FIND_ROUTE")
        findRoute(fields, count);

    else if(fields[0] == "HISTORY")
        showHistory();

    else if(fields[0] == "STATS")
        statistics();

    else
        cout << "ERR|Unknown command";
}

// ---------------- MAIN ----------------

int main()
{
    loadData();

    string commandLine;

    getline(cin, commandLine);

    processCommand(commandLine);

    return 0;
}
