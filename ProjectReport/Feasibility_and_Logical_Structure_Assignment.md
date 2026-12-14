# Feasibility Analysis and Logical Structure of the Campus Lost and Found System

<strong>Student:</strong> ____________________  
<strong>Module:</strong> ____________________  
<strong>Submission date:</strong> 23 August 2026  

## Introduction and Project Overview

The <strong>Campus Lost and Found System</strong> is a web-based application designed to support the management of lost and found items within a university environment. It aims to provide a structured and efficient platform where students, staff, and administrators can report missing items, publish found items, search records, submit claim requests, and complete final handover procedures with proper evidence. The central objective of the system is to reduce confusion, improve transparency, and create a reliable digital process for property recovery on campus.

The system is not simply a data-entry tool. It represents a practical workflow that mirrors how a campus administrative office would handle lost and found activities in real life. When an item is reported as lost, the user needs a clear method to describe it, upload relevant information, and track whether a match has been found. When someone finds an item, they should be able to post details and maintain the trust of the system by submitting valid records. When a claimant requests an item, the institutional process requires review, verification, and evidence before a decision is made. This process is crucial because campus property recovery involves not only matching objects, but also protecting the rights of owners, avoiding false claims, and ensuring safe and accountable handover.

The target users of the system are mainly three categories: students, campus staff, and administrators. Students and regular users are expected to search for missing items, add new records, and file claims. Academic or administrative staff may review claims and confirm ownership or deny requests when evidence is insufficient. Administrators manage categories, user accounts, approvals, audit logs, and system-wide information. This user segmentation is important because it aligns with real-world digital governance; not all users should have the same authorization level. The application therefore uses a role-based approach supported by Identity and authorization rules.

The system includes several key functional areas. These include item posting, category management, search and filtering, claim submission, claim review, proof handling, feedback, and audit logging. It uses <strong>ASP.NET Core MVC</strong>, <strong>Entity Framework Core</strong>, <strong>SQLite</strong>, and Identity-based authentication to implement these functions. The project also follows a layered architecture, separating the user interface, business rules, domain model, and persistent data access. This model helps maintain clarity and reduces complexity because the functionality is distributed in a deliberate and organized way.

## User and Functional Requirements

Requirements analysis is one of the most important stages in the development process because a system can only be successful if it meets the needs of its users and behaves according to the expected workflow. In this project, the user requirements were derived from the operational purpose of the system and the real challenges of campus lost and found management. These requirements consist of both functional and non-functional aspects.

The main user requirements include the ability to:

- create and manage item records for lost or found objects;
- upload or attach images to item posts where needed;
- search and filter items by keywords, type, status, and category;
- submit a claim for an item that may belong to the user;
- review claims and provide decisions by authorized staff or administrators;
- maintain clear communication between stakeholders through contact information and notes;
- receive feedback on returned items and system quality;
- access audit information to verify what actions occurred and by whom.

The functional requirements reflect the expected behaviour of the application. The system must allow item creation, claim processing, status changes, item closure, audit recording, and feedback collection. A user who posts an item must be able to define the title, category, description, item type, and relevant status. An authorized reviewer must be able to accept or reject a claim depending on evidence. The system must also preserve historical information so that actions such as item status changes or review decisions are not lost.

The non-functional requirements are equally important. The system must be secure, responsive, easy to use, and maintainable. Since the project involves personal information, user roles, and potentially sensitive handling of claims, data integrity and authorization are essential. The architecture must also support future expansion without rewriting the whole design. The use of a layered structure and a relational database helped fulfill these expectations.

## Part A: Feasibility of User and Functional Requirements

Feasibility analysis is a critical process in system development because it determines whether the proposed requirements are realistic, achievable, and beneficial within the project constraints. In this project, feasibility was assessed before finalizing the design so that the team could distinguish high-value requirements from optional or risky features. The assessment was based on several dimensions: technical, operational, economic, and scheduling feasibility.

### 1. Technical Feasibility

Technical feasibility examined whether the project could realistically be implemented using available tools, frameworks, and coding knowledge. The project was built using <strong>ASP.NET Core MVC</strong>, which is a suitable framework for creating secure and scalable web-based applications. <strong>Entity Framework Core</strong> was used as the object-relational mapper, enabling efficient database operations without writing excessive low-level SQL code. <strong>SQLite</strong> was chosen because it is light, flexible, and suitable for a campus-level prototype or small deployment.

The system also required authentication, role allocation, validation, database migration, and search functions. These technical requirements were feasible because the chosen stack already supported them through built-in APIs and libraries. For example, Identity provided user management, FluentValidation helped enforce input constraints, and the repository pattern structured persistent access to the database. As a result, technical feasibility was achieved because the required technologies were available and appropriate for the problem domain.

### 2. Operational Feasibility

Operational feasibility considered whether the system could work effectively in the daily routines of campus users. The project was designed around realistic processes: a student loses an item, a finder reports it, a claimant asks for an item, and staff verify the request. This process reflects actual operations found in many university services and therefore makes the system operationally meaningful.

The system was designed to make these tasks simple and understandable. Users can create posts easily, browse items, search for matches, and submit claims without requiring technical expertise. Staff and administrators are assigned distinct roles so that approval decisions are separated from ordinary user actions. This is a strong operational decision because it reflects a realistic campus procedure, where not every user is authorized to make ownership-related decisions.

Operational feasibility also required attention to usability and accountability. The application supports status tracking, audit records, and evidence collection so that staff can review previous actions. This helps reduce confusion and ensures that the right person is responsible for the final decision. The result is a system that is not only technically valid but also practical in a real campus environment.

### 3. Economic Feasibility

Economic feasibility focuses on whether the project can be developed and maintained within acceptable cost constraints. In this project, the use of open-source technologies and a lightweight database substantially reduced costs. Using the .NET ecosystem and SQLite meant the project did not require expensive commercial licensing, cloud infrastructure, or large hosting platforms. This is particularly important for an academic or campus-level system where funding may be limited.

The project also avoided adding features that would significantly increase maintenance costs without delivering major value. For example, the system did not depend on cloud-native microservices, advanced artificial intelligence matching, or real-time collaboration features from the beginning. Instead, it focused on the basic but essential operational cycle: posting, searching, claiming, reviewing, and handing over items. This approach improved economic feasibility because it prioritizes value and avoids unnecessary expenditures.

### 4. Scheduling Feasibility

Scheduling feasibility asked whether the required features could be completed within the available timeline. Such analysis is critical in software development because delays often occur when teams try to deliver too much too quickly. In this project, the design prioritized the essential user journey first and deferred secondary features to future improvements. This included item posting, claim submission, approval, and evidence tracking before advanced functionalities such as image recognition or automated notifications.

The project also used a modular design, which made implementation easier to divide into manageable phases. Domain entities, service logic, repository implementations, UI controllers, and tests could be developed incrementally, allowing progress to be monitored and adjusted. This scheduling strategy minimized risk and ensured the project remained realistic within the expected development timeframe.

### Feasibility Summary Table

| Feasibility area | Key question | Assessment result | Project decision |
|---|---|---|---|
| <strong>Technical</strong> | Can the system be built with existing tools? | Yes | Use ASP.NET Core MVC with SQLite and EF Core |
| <strong>Operational</strong> | Will the system support real campus use? | Yes | Use roles, status tracking, and claim review |
| <strong>Economic</strong> | Is the solution affordable? | Yes | Use open-source tooling and lightweight database |
| <strong>Schedule</strong> | Can the system be delivered in time? | Yes, with phased delivery | Focus on core functionality first |

The feasibility analysis succeeded because it balanced user needs against technical and economic limitations. In other words, the project was designed around realistic functionality rather than unrealistic or unnecessary features. This ensured that the final product could provide real value without overextending the team or the budget. <strong>Feasibility analysis therefore served as a decision-making tool that aligned the system with its practical constraints.</strong>

## Part B: Justification of the Logical Structure

The logical structure of the project is a key factor in its success because it defines how system components are organized and how they communicate with one another. The <strong>Campus Lost and Found System</strong> uses a layered architecture, which is suitable for medium-sized systems that require separation of concerns, maintainability, and clarity. The design distributes responsibilities among the user interface, business logic, data model, and persistence layers.

### 1. Layered Architecture and Its Importance

The system is organized into several layers. The <strong>Web layer</strong> contains controllers, views, and user interaction logic. The <strong>Application layer</strong> contains service interfaces, business services, DTOs, and validators. The <strong>Domain layer</strong> defines the core entities and business concepts, such as items, claims, categories, feedback, audit logs, and handover records. The <strong>Infrastructure layer</strong> handles database access, repositories, and the connection to SQLite. The <strong>Tests layer</strong> validates the behaviour of important workflows.

This separation is important because each layer has a distinct responsibility. The Web layer is responsible for user interaction, while the Application layer is responsible for business rules and validation. The Domain layer stores the actual concepts of the system, and the Infrastructure layer manages data persistence. This is consistent with good software engineering practice because it reduces coupling between components and makes the system easier to update.

### 2. Justification for the Chosen Architecture

There are several reasons the layered architecture was considered appropriate for this project. First, it provides <strong>separation of concerns</strong>. The UI is not responsible for business logic, and the data layer does not decide how users interact with the system. This keeps the code clean and reduces the risk of errors caused by mixing responsibilities.

Second, the architecture improves <strong>maintainability</strong>. If a validation rule or search method needs to be updated, it can be changed in the relevant service or validator without affecting unrelated interfaces. This also makes it easier to extend the system with future features such as reporting, notifications, or admin dashboards.

Third, the architecture improves <strong>testability</strong>. Service methods can be tested in isolation, and repository logic can be tested with in-memory or SQLite test contexts. Because the project includes validators and integration tests, the team can confirm that claim workflows, item creation, and validation rules behave as expected.

Fourth, the architecture contributes to <strong>security and consistency</strong>. User actions such as item creation and claim approval are controlled by services and validation logic, rather than by direct manual handling in the UI. This ensures that rules are applied consistently across the system and that inappropriate actions are prevented.

### 3. Logical Component Relationships

The structure of the application is designed to support realistic information flows. A user interacts with a controller in the Web layer, which calls a service in the Application layer. The service may validate the request and then call repository methods in the Infrastructure layer. The repository accesses the database context, which stores records in SQLite. In this way, the logic is centralized and the user request moves through a structured pipeline.

This process flow is suitable for a lost and found system because the operations involve data validation, authorization, and persistent tracking. For example, when a claim is submitted, the request is not simply written to the database. It is validated, checked against an item, reviewed by a staff member, and then stored with the relevant status. This reduces risk, ensures traceability, and maintains a reliable audit trail.

### Highlighted Architecture Diagram: Claim Review Module

```mermaid
flowchart TB
    U[Student or Staff] --> W[ClaimsController]
    W --> S[ClaimService]

    S --> V[Validators]
    S --> R[IClaimRepository]
    S --> A[AuditService]
    S --> E[ClaimRequest, Status, HandoverRecord]

    R --> D[Entity Framework Core]
    A --> D
    E --> D
    D --> DB[(SQLite Database)]
```

This diagram clarifies the relationships among the major modules in the system. The user sends a request through the controller, the service handles business logic, validations ensure correctness, and the repository writes or retrieves the data. The audit service records important events such as review decisions and status changes so that the system can be trusted and monitored.

### 4. User and Business Needs Reflected in the Logical Structure

The architecture is not arbitrary; it was influenced by the needs of the users and the business processes it supports. Students need a simple and intuitive interface for posting lost or found items. Staff members need tools to review claims fairly and consistently. Administrators require security, auditability, and control over categories and user actions. The project design aligns with these requirements by giving each part of the application a specific role.

From a business perspective, the system must be efficient, secure, and accountable. A campus lost and found process cannot be random or informal; it must prevent false claims and ensure that belongings are returned to the correct person. The layered structure and role-based authorization support this because they reduce the chance of unauthorized or inconsistent actions. The database also preserves historical records, which is essential for institutional accountability.

The logical structure also supports future business growth. If the institution later needs notifications, reporting dashboards, or broader analytics, the same architecture can accommodate new modules without major disruption. This is a major advantage because a well-designed structure is adaptable, not just functional.

### 5. Process Model and Development Justification

The project follows an <strong>iterative incremental model</strong>. In this model, development is performed in small stages, each producing a usable segment of the system. The team can start with core domain classes and database design, then add item functionality, followed by claim handling, auditing, and later administrative features. This model is appropriate for a system that must evolve while maintaining stability.

The iterative approach is supported by migrations, validators, and tests. Each update is verified before the next stage begins, allowing improvements to be made based on feedback. The process model is consistent with user expectations because the essential workflow is delivered early, while additional improvements are introduced gradually. This reduces risk, supports feedback, and ensures the project remains aligned with the needs of the end users.

### Highlighted Process Model

```mermaid
flowchart TB
    RQ[Requirements] --> PL[Plan increment]
    PL --> DE[Design and implement]
    DE --> TE[Test and validate]
    TE --> FB[Review feedback]
    FB --> PL
```

This process model demonstrates that the system was not built as a single large release without checks. Instead, each increment is reviewed, validated, and adjusted. This approach is highly suitable for institutional systems where reliability matters.

## Project Backlog, Schedule, and Risk Analysis

### Highlighted Backlog and Schedule

| Priority | Module/Feature | Reason for inclusion | Planned stage |
|---|---|---|---|
| 1 | Domain and database structure | Establishes core entities and persistence | Foundation |
| 2 | User identity and authorization | Controls access and protects user data | Foundation |
| 3 | Item posting and search | Core use case for lost and found records | Core functionality |
| 4 | Category and validation rules | Improves accuracy and user guidance | Core functionality |
| 5 | Claim submission and review | Key workflow for ownership verification | Core functionality |
| 6 | Audit logging and handover proof | Increases accountability and trust | Governance |
| 7 | Feedback and admin tools | Supports user communication and management | Governance |
| 8 | Advanced enhancements | Notifications, reporting, and automation | Future improvements |

The schedule prioritizes the user journey from item registration to final resolution. This is important in system development because the first version should solve the central problem before additional features are added. A strong backlog ensures that the project stays organized and that work is not delivered without a clear rationale.

### Highlighted Risk Analysis Log

| Risk | Likelihood | Impact | Mitigation |
|---|---:|---:|---|
| False or dishonest claim | Medium | High | Review workflow, evidence requirements, and audit logs |
| Invalid or unsafe input | Medium | Medium | Validators, data constraints, and controlled file handling |
| Database migration issues | Low | High | Use migration checks and test validation |
| Scope creep | High | High | Prioritize core features and defer enhancements |
| Insufficient user trust in the system | Medium | High | Provide transparent workflows and administrative oversight |

The risk analysis confirms that the project environment includes both operational and technical concerns. These risks were reduced through validation, controlled access, and a clear emphasis on the essential system workflow. The presence of risk analysis is an important sign of mature system thinking because it shows that the team managed uncertainty rather than assuming the project would proceed without problems.

## Conclusion

The <strong>Campus Lost and Found System</strong> is a relevant and practical project because it addresses a real campus need through a logical and structured approach. The feasibility analysis showed that the system was technically possible, operationally useful, economically reasonable, and schedule-aware. The architecture was also justified because it organizes the system in a way that supports security, maintainability, and future expansion.

A strong system is not only one that has attractive features or a modern interface. It is a solution that fits the real-world needs of its users, aligns with business processes, and is built on a clear technical design. This project has met those standards by combining a practical workflow, layered architecture, clear role definitions, and a realistic plan for implementation. The project demonstrates that good system development depends on more than programming; it relies on careful analysis, justified design, and continuous evaluation.

## References

1. Campus Lost and Found project README, `CampusLostAndFound/README.md`.
2. Microsoft, <strong>ASP.NET Core MVC documentation</strong>, https://learn.microsoft.com/aspnet/core/mvc/.
3. Microsoft, <strong>Entity Framework Core documentation</strong>, https://learn.microsoft.com/ef/core/.
4. Microsoft, <strong>ASP.NET Core Identity documentation</strong>, https://learn.microsoft.com/aspnet/core/security/authentication/identity.
5. Martin, R. C. <strong>Clean Architecture</strong>. Prentice Hall, 2017.
6. Pressman, R. S. <strong>Software Engineering: A Practitioner's Approach</strong>. McGraw-Hill, 2014.
7. Sommerville, I. <strong>Software Engineering</strong>. Pearson, 2015.

This assignment has been prepared as a formal academic report and reflects the practical development of the Campus Lost and Found System.
