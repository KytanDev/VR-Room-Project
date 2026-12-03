# Blacksmith VR – Development Report & Reflection

Module: GAME07008 – VR Application Development 3\
Student: Krystian Szarwas Vel Sarwas\
Student ID: A00330918\
Academic Year: 2026/2027\
Development Environment: Unity / C#\

## 1. Introduction

For this assessment, I developed a virtual reality blacksmithing simulation in which the player is responsible for forging
and assembling a weapon through a series of physical interactions. 

The project was developed with the primary objective of creating an interactive VR experiences that incorporates the techniques covered
throughout the module while expanding upon them through independently developed gameplay systems

Rather than creating a collection of unrelated VR interactions, I wanted to develop a cohesive gameplay loop in which interaction
serves a purpose and contributes towards a final objective. Blacksmithing provided an appropriate setting for this, 
as it naturally incorporates physical manipulation, tool usage, object placement and sequential tasks. 

My main focus throughout development was gameplay programming, system design and physical interactions.

## 2. Project Objectives and Gameplay

The objective of the application is to allow the player to manufacture a weapon through a multi-stage blacksmithing process. 

The player progresses through the following gameplay loop:

    1. Prepare and heat the material using the forge.
    2. Use the hammer and anvil to progress through the forging stages.
    3. Complete the forging process. 
    4. Attach the weapon handle.
    5. Deposit the completed weapon into the designated completion area. 
    6. Receive feedback based on their performance. 

The application also incorporates a scoring system, instructional prompots and a restart mechanism, allowing the player to repeat the experience.

I wanted the player to feel as though they were physically performing the task rather than simply activatinga  sequence of predetermined events. 

## 3. Technical Achievement

### 3.1 VR Object Interaction

The application utilises Unity's XR Interaction Toolkit to allow the player to grab, manipulate and position objects within the environment.

Grabbable objects form the foundation of gameplay, particularly the hammer and billet. Unlike traditional desktop applications, VR interactions must account for the player's physical movements and potentially unpredictable behaviour.

This required consideration of Rigidbody behaviour, collision detection, XR selection events and the relationship between player-controlled objects and the environment.

### 3.2 Forging System

The forging system is the primary gameplay mechanic of the application and is primarily managed by the MetalWorkpiece and DeformationHammer scripts.

Rather than counting every collision as a successful hammer strike, I implemented an impact validation system that considers the velocity of the hammer, the direction of impact and the temperature of the metal.

The hammer's velocity is calculated during FixedUpdate() by measuring the displacement of the hammer head between physics updates.

```csharp
measuredHeadVelocity =
    (headPosition - previousHeadPosition) / Time.fixedDeltaTime;
```

This provides an alternative to Unity's collision-relative velocity, which is not always representative of the player's physical controller movement.

I also used the dot product between the normalised impact velocity and the collision surface normal to determine the alignment of the strike.

```csharp
float alignment = Mathf.Abs(
    Vector3.Dot(relative / speed, contact.normal));
```

This allows the system to distinguish between direct impacts and weaker, glancing strikes.

The resulting impact strength is converted into a value between 1 and 10 forging points. These points contribute towards the current forging stage, with the workpiece progressing through different models as the required point thresholds are reached.

To prevent multiple hits being registered from a single swing, I implemented both a cooldown and a rearming mechanism. The hammer must move a sufficient distance away from the workpiece before another impact can be registered.

This was particularly important because simply tapping or resting the hammer against the metal could previously result in multiple impacts being registered.

### 3.3 Finite State Machine

To manage the progression of the workpiece, I implemented a finite state machine through the BlacksmithStateMachine script.

The state machine consists of six states:

- Unheated\
- Heating\
- Forgeable\
- Forging\
- BladeFinished\
- Assembled\

The current state is determined by the temperature, forging progress and whether a handle has been attached to the workpiece.

State changes are communicated through an OnStateChanged event, providing a way for other systems to respond to changes in the workpiece without having to duplicate the state determination logic.

Separating these states helped organise the gameplay progression and made it easier to determine what the player should currently be doing.

The forging process is not entirely linear, as the workpiece can cool down during forging, requiring the player to return it to the forge.

### 3.4 Temperature Simulation and Bellows

I wanted the forge to be more than a decorative asset or a simple placement and removal interaction. To achieve this, I implemented a temperature simulation and an interactive bellows system.

The ForgeHeating script maintains a normalised airflow value between 0 and 1. Each successful bellows stroke increases the airflow, which gradually decreases over time.

The heating rate is calculated using the base heating rate, a multiplier and the current airflow.


This means the player must actively operate the bellows to heat the metal rather than simply leaving it inside the forge.

The bellows themselves use vector mathematics to determine how far the player's hand has travelled along the pumping axis.

A stroke is only registered once the lever reaches a specified threshold, and the player must return it towards its original position before another stroke can be registered.

The workpiece also gradually cools when removed from the forge. Forging is only possible above a minimum temperature, while forging outside the optimal temperature range negatively affects the final quality.

To communicate temperature visually, I used colour interpolation between cold and hot colours, applying the resulting colour through a MaterialPropertyBlock.

### 3.5 Experimental Procedural Mesh Deformation

During the development of the application, I also experimented with procedural mesh generation and runtime mesh deformation.

The DeformableMetal script generates a six-sided billet at runtime using configurable dimensions and surface resolutions.

Rather than generating completely independent vertices for each face, I used a dictionary to associate grid coordinates with shared vertex indices. This prevents the faces of the mesh from separating along their edges when individual vertices are moved.

The deformation system converts world-space impact positions and surface normals into local space before determining which vertices fall within the specified deformation radius.

I implemented a smooth falloff function so that vertices closer to the impact position are affected more significantly than those further away.

```csharp
float t = 1f - distance / radius;
float influence = t * t * (3f - 2f * t);
```

The system supports pushing, pulling and smoothing the mesh. Vertex adjacency is calculated during mesh generation, allowing the smoothing operation to interpolate vertices towards the average position of their connected neighbours.

Although I ultimately used staged models for the main forging mechanic, this experimental system allowed me to explore procedural geometry and the possibility of implementing more realistic metal deformation in the future.

### 3.6 Weapon Assembly and Completion

Following the forging process, the player must attach a handle to the weapon using an XRSocketInteractor.

The socket is only enabled once the forging process has been completed.

One consideration was the interaction between the blade and handle colliders. Once the handle is attached, collisions between the two components are temporarily ignored to prevent the handle from physically pushing the blade away.

These collisions are restored if the handle is removed.

Once assembled, the weapon can be deposited into its designated area... the bin.

The DoneBin script validates that the blade is finished, a handle is attached and the player has released the weapon before allowing the commission to be completed.

This prevents unfinished weapons or accidental trigger interactions from awarding a score.

### 3.7 Scoring and Player Feedback

The scoring system evaluates the player's craftsmanship rather than simply rewarding completion.

Each workpiece begins with a quality value of 100. Weak strikes, striking cold metal and forging outside the optimal temperature range reduce this value.

The final score consists of two weighted components:

- Forging quality: 85 points.
- Successful assembly: 15 points.

The resulting score is converted into a grade ranging from F to S, accompanied by some rather questionable customer feedback.

I also implemented an impact pop-up system to provide real-time feedback on individual hammer strikes. The hammer script additionally supports audio, particle effects and controller haptics, with the intensity of feedback influenced by the strength of the impact.

The aim was to communicate the effectiveness of the player's actions without requiring them to constantly look at a UI.

### 3.8 Commission Management and Replayability

The BlacksmithOrderManager manages the current customer commission and determines whether the player is eligible to begin another order.

Rather than manually resetting every Rigidbody, socket, temperature value and gameplay system, I opted to reload the scene once the player requests another commission.

A static order index persists between scene reloads, allowing the customer request and order number to change while resetting the physical environment.

This simplified the restart process and reduced the likelihood of physics objects or gameplay systems retaining unwanted states between commissions.

The commission board communicates the player's current objective and provides structure to the overall gameplay experience.

## 4. Technical Difficulties and Limitations. 

One of the main difficulties was hit registration of the physics-based hammer. It would often register multiple hits when the player barely tapped the metal or didn't bring 
the hammer back up in time, which wasn't realistic and rather pain inducing when trying to get a high score. 

I also had issues with the UI syncing with the actual progress due to the many systems and constant switching between what you are doing it had a few tantrum fits before I got it working.

While not a technical difficulty a severe limitation was the lack of assets online and my lackluster modelling skills meant the application is not the most immersive in appearance. 

Given additional development time, I would improve impact validation, physical stability (objects like to glitch through eachother), feedback, weapon variety and the depth of the forging mechanics. 
As well as take the time to make the assets I wanted to make it look like an actual blacksmithing game. 

## 5. Tutorial Activities and Independent Learning

In addition to the original VR application prototype, I have completed the tutorial activities and majority of the extension activities. These are available to see in the Git repository. 

Although I acknowledge my terrible attendance, I indepentendly worked through the learning materials and completed the activities. 
While I understand the assessment brief requires the extension activities to be demonstrated to the lectuer and I understand my absence in lectures has to have an effect on my grade, 
Which is why I didn't argue over not getting points for the extensions. 

I however, do not see a reason to take away marks for the tutorial activities based on my attendance, the learning resources were given to us and the fact I did complete them should stand for
at least partial credit.

The blacksmithing application as well as this repository demonstrate my ability to apply the knowledge gained through the module and show a level of independent learning. 

## 6. Personal Reflection

My primary interest lies in gameplay programming and the development of underlying gameplay systems, which influenced my approach to the project. 

I found the implementation of physical interactions interesting as VR introduces a challenge less prominent in traditional game development. The player has a lot more freedom over how
they interact with the environment, meaning that gameplay systems have to account for behaviour that can't always be predicted. 

The project reinforced the importance of seperating physical simulation from gameplay logic. Physical collisions and interactions don't always mean that a meaningful gameplay interaction 
took place. 

It also demonstrated the importance of player feedback, and my lack of use of it. A mechanic that is usually intuitive in traditional games becomes much less intuitive when you've more
freedom, freedom which comes with a VR application. 

If I was to develop the application further, I would put greater emphasis on physical interaction testing earlier in development, rather than leaving it and having future me deal with it 
when it becomes a noticebly bigger pain further in development. 

Overall, I am somewhat satisfied with what I achieved. I wish I could've done more for the blacksmithing application and turned it into a more immersive experience, I'm also not satisfied 
with the level of attention and lack thereof I showed in lectures and throughout the module. Developing in VR has been extremely fun to me and I enjoy being able to interact with what I
develop on a deeper level than conventional game development, I would also probably take a much deeper dive into the physics side of the application and try to eliminate using rigidbodies
they never work the way you want them to and I prefer writing my own physics, however this was too out of my comfort zone to do so which such a short time frame. 