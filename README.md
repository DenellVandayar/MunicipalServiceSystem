# Municipal Service Application
Student Number:ST10373357

Youtube Video Link : https://youtu.be/VBDxTXlJgCo?si=r7zbO5Q473MluSuT

## Overview
The Municipal Service App is a WPF-based desktop application designed to help municipal staff manage service requests efficiently. Users can:

- Submit new service requests
- Track the status of requests
- Filter and sort requests by **priority, status, category, and dependencies**
- View dependencies between requests and process them efficiently
- View, search, and sort **local events** and **municipal announcements**
- See **recommended events** based on user searches

The application leverages several advanced **data structures** to improve performance and organization of the Service Request Status feature.

---

## Table of Contents
1. [Requirements](#requirements)
2. [Compilation and Running](#compilation-and-running)
3. [Using the Application](#using-the-application)
4. [Service Request Status Features](#service-request-status-features)
5. [Implemented Data Structures](#implemented-data-structures)
6. [Contribution of Data Structures to Efficiency](#contribution-of-data-structures-to-efficiency)
7. [Example Usage](#example-usage)
8. [Local Events & Announcements Features](#local-events--announcements-features)
9. [Summary](#summary)

---

## Requirements
- **Visual Studio 2022** (or later)  
- **.NET 6** or **.NET Core 3.1** (depending on project setup)  
- **Windows OS**

---

## Compilation and Running
1. Clone or download the project to your local machine.  
2. Open the project in Visual Studio.  
3. Restore NuGet packages if required:  
4. Build the project:  
5. Run the project:  



The **Main Window** will appear, allowing access to features like **Report Issues**, **Service Request Status**, and **Local Events & Announcements**.

---

## Using the Application

### Main Window
- **Report Issues**: Submit a new service request. Fill in **Location, Category, Description**, and optional **Attachment**.  
- **Service Request Status**: View all service requests and filter by **status, priority, category, or dependencies**.  
- **Local Events & Announcements**: View municipal events and announcements.  

---

## Service Request Status Features
- **Search**: Enter a keyword to search requests by **category** or **description**.  
- **Filter Buttons**:
- **By Status (AVL)** – Sorts requests by status: `Pending → InProgress → Resolved`  
- **By Priority (Heap)** – Displays requests by priority: `High → Medium → Low`  
- **By Category (BST)** – Groups requests alphabetically by category  
- **By Dependencies** – Shows requests in a dependency tree for workflow management  
- **Filter by Priority (Dropdown)** – Filter requests by selected priority  
- **Reset Filters**: Returns the display to the default order by **Request ID**  
- **Double-click a request**: Update its status via a popup window  

---

## Implemented Data Structures

### 1. AVL Tree (`ServiceRequestAVL`)
- **Purpose**: Maintain requests sorted by **status** while keeping the tree balanced  
- **Efficiency**: O(log n) insertion, deletion, and traversal  
- **Example**: Sorting requests: `Pending → InProgress → Resolved`

### 2. Binary Search Tree (`ServiceRequestBST`)
- **Purpose**: Organize requests by **category** alphabetically  
- **Efficiency**: O(log n) insertion and search (average case)  
- **Example**: Retrieve all requests under "Garbage" or "Water Supply"

### 3. Red-Black Tree (`ServiceRequestRBTree`)
- **Purpose**: Keep requests sorted by **priority** dynamically while maintaining balance  
- **Efficiency**: O(log n) insertions/deletions; ensures fast sorting for large datasets  
- **Example**: Display requests from High → Medium → Low priority  

### 4. Max Heap (`PriorityHeap`)
- **Purpose**: Quickly retrieve the **highest priority request**  
- **Efficiency**: O(1) retrieval for max priority, O(log n) insertion  
- **Example**: Display top-priority requests efficiently  

### 5. Graph (`ServiceRequestGraph`)
- **Purpose**: Model **dependencies** between requests  
- **Efficiency**: Quick dependency analysis, prevents processing a request before prerequisites  
- **Example**: Request A depends on Request B → B must be completed first  

### 6. Dictionary (`AllRequests`)
- **Purpose**: Store all requests keyed by `RequestId`  
- **Efficiency**: O(1) lookup for updates, deletions, or retrieval  

---

## Contribution of Data Structures to Efficiency
- **AVL Tree**: Fast insertion, deletion, and sorted traversal by status  
- **BST**: Quick category-based filtering  
- **Red-Black Tree**: Maintains priority sorting dynamically  
- **Max Heap**: Fast retrieval of highest priority requests  
- **Graph**: Efficient dependency tracking  
- **Dictionary**: Instant access to any request by ID  

Together, these structures ensure **rapid filtering, searching, and dependency handling**, optimizing municipal staff workflow and scaling well as the number of requests grows.

---

## Example Usage

### Add a Request
```csharp
var issue = new Issue 
{ 
    Location = "Main St", 
    Category = "Water Supply", 
    Description = "No water" 
};
ServiceRequestManager.AddNewRequest(issue);
```
### Filter by Priority
```csharp
var highPriorityRequests = ServiceRequestManager.RBTree.GetAllByPriorityDesc()
                             .Where(r => r.Priority == "High");
```
### Update Status
```csharp
var request = ServiceRequestManager.AllRequests[1];
ServiceRequestManager.RequestAVL.Remove(request);
request.Status = "InProgress";
ServiceRequestManager.RequestAVL.Insert(request);
```

## Summary

The combination of AVL tree, BST, Red-Black tree, Max Heap, Graph, and Dictionary ensures the Service Request Status feature:

Maintains sorted orders efficiently

Supports rapid filtering and searching

Handles dependencies intelligently

Scales as the number of requests grows

This makes municipal staff workflow faster, organized, and easier to maintain.


