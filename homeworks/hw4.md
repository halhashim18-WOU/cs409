# CS 409 - Homework 4 

## Write a Requirements Specification

In this homework you are tasked with writing the full requirements specification for one of the user stories for a Task management app: 

> As a user of a task management application, I want to quickly add a new task with relevant details, so that I can capture and organize my commitments without having to remember them.


## Brainstorm the Requirements

You are both the software engineer and the client/stakeholder/user.  Simulate it.  What exactly do you want it to look like and do?  How do you want it to behave? What are the edge cases? The things that can go wrong? The things a user might do that are are unexpected?

## Write it up so it's ready to be implemented

You'll need to write at least 5 acceptance criteria in the given [BDD/Gherkin](https://cucumber.io/docs/gherkin/reference/) syntax (Given, When, Then).  There's no need to try to estimate, just leave that one blank.

Each acceptance criteria is a way to validate the original user story, but covers a different path for the user. Maybe it handles an error condition, maybe it handles the exact perfect happy path when things go well. 

Example (you can't use this one):

**Scenario 1**: Create a task with minimal information
- Given the user is using the task management application
- When the user creates a task titled "Schedule dentist appointment" and saves it
- Then the task appears in the Inbox with an incomplete status.


## Tips

- Be very specific
- Cover all possibilities, i.e. just like in testing, define both positive and negative behavior/functionality 
- Modeling artifacts are required: images, sketches, wireframe mockups or screenshots are very effective ways to say how you want something to look, with little effort.  Include these as files in your repository and then add a link to them in the markdown file.

## Turn it in

Add your markdown file and any supporting images or documents to the hw4 folder in your Git repository and push. 