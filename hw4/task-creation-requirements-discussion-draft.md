# User Story: Quickly Add a New Task — Discussion Draft

## Description

**As a** user of a task management application,  
**I want** to quickly add a new task with relevant details,  
**so that** I can capture and organize my commitments without having to remember them.

The **Current Task List** contains an **Add Task** button. Selecting it opens the **Expanded Form** underneath the same list. The user can enter task information, add the task, or cancel without leaving the page.

## Acceptance Criteria

### Scenario 1: Open the Add Task form

**Given** the user is viewing the Current Task List  
**And** the Add Task form is closed  
**When** the user selects Add Task  
**Then** the Expanded Form opens underneath the current list  
**And** the existing tasks remain visible

### Scenario 2: Add a task with relevant details

**Given** the Expanded Form is open  
**And** Normal priority is selected by default  
**When** the user enters the title "Submit expense report"  
**And** the user optionally enters a description and future due date  
**And** the user selects Add Task  
**Then** the new task appears in the Current Task List  
**And** the task starts as incomplete  
**And** the task contains the entered details

### Scenario 3: Try to add a task without a title

**Given** the Expanded Form is open  
**When** the user selects Add Task without entering a title  
**Then** the task is not added  
**And** the title field shows that a title is required  
**And** the other entered information remains in the form

### Scenario 4: Select a past due date

**Given** the user entered a title and selected a due date in the past  
**When** the user tries to add the task  
**Then** the form warns that the due date is in the past  
**And** the user can save it anyway or change the date

### Scenario 5: Cancel adding a task

**Given** the user entered information in the Expanded Form  
**When** the user selects Cancel  
**Then** no task is added  
**And** the entered information is discarded  
**And** the form closes

### Scenario 6: The task cannot be saved

**Given** the user entered valid task information  
**When** the application cannot save the task  
**Then** the form shows that the task could not be saved  
**And** the entered information remains in the form  
**And** the user can try again

## Modeling Artifact

The Figma wireframe shows the Current Task List, the Expanded Form, and the validation and warning state.

![Figma draft of the Add Task feature](task-creation-wireframe-figma-draft.png)

## Additional Details

- **Priority:** High
- **Estimate:**
- **Dependencies:** A current task-list page and a way to store tasks
- **Notes:** Existing-task checkboxes mark tasks complete. New tasks start as incomplete, the list stays visible while adding a task, and priority defaults to Normal.

