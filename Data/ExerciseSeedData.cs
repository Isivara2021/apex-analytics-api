using ApexAnalytics.API.Models;

namespace ApexAnalytics.API.Data
{
    public static class ExerciseSeedData
    {
        public static List<ExerciseCategory> GetCategories()
        {
            return new List<ExerciseCategory>
            {
                new() { Name = "Chest" },
                new() { Name = "Back" },
                new() { Name = "Legs" },
                new() { Name = "Shoulders" },
                new() { Name = "Arms" },
                new() { Name = "Core" }
            };
        }

        public static List<Exercise> GetExercises(Dictionary<string, int> categoryIds)
        {
            return new List<Exercise>
            {
                // CHEST
                new()
                {
                    CategoryId = categoryIds["Chest"],
                    Name = "Barbell Bench Press",
                    Equipment = "Barbell",
                    Difficulty = "Intermediate",
                    PrimaryMuscles = "Pectoralis Major",
                    SecondaryMuscles = "Anterior Deltoid, Triceps",
                    Description = "A compound pushing movement that develops upper body strength by pressing a barbell away from the chest while lying on a bench.",
                    Instructions = "Lie on bench|Grip bar slightly wider than shoulder width|Lower bar toward chest|Press upward until arms extend",
                    CommonMistakes = "Excessive arching|Incorrect grip width|Bouncing the bar",
                    Benefits = "Increases chest strength|Builds pushing power|Improves upper body development"
                },
                new()
                {
                    CategoryId = categoryIds["Chest"],
                    Name = "Incline Bench Press",
                    Equipment = "Barbell",
                    Difficulty = "Intermediate",
                    PrimaryMuscles = "Upper Pectoralis Major",
                    SecondaryMuscles = "Anterior Deltoid, Triceps",
                    Description = "Targets the upper chest by pressing a barbell on an inclined bench.",
                    Instructions = "Set bench to 30-45 degree incline|Grip bar slightly wider than shoulders|Lower bar to upper chest|Press upward until arms extend",
                    CommonMistakes = "Too steep an incline|Flaring elbows excessively|Partial range of motion",
                    Benefits = "Targets upper chest|Improves shoulder stability|Builds pressing strength"
                },
                new()
                {
                    CategoryId = categoryIds["Chest"],
                    Name = "Dumbbell Press",
                    Equipment = "Dumbbells",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Pectoralis Major",
                    SecondaryMuscles = "Anterior Deltoid, Triceps",
                    Description = "A pressing movement using dumbbells that allows greater range of motion than a barbell.",
                    Instructions = "Lie on bench holding dumbbells at chest level|Press dumbbells upward|Lower with control back to start",
                    CommonMistakes = "Letting dumbbells drift too wide|Locking elbows aggressively",
                    Benefits = "Greater range of motion|Improves muscle balance|Reduces shoulder strain"
                },
                new()
                {
                    CategoryId = categoryIds["Chest"],
                    Name = "Cable Fly",
                    Equipment = "Cable Machine",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Pectoralis Major",
                    SecondaryMuscles = "Anterior Deltoid",
                    Description = "An isolation movement that targets the chest through a fly motion using cables.",
                    Instructions = "Stand between cable towers|Grip handles with slight elbow bend|Bring hands together in front of chest|Return with control",
                    CommonMistakes = "Using too much weight|Bending elbows too much (turns it into a press)",
                    Benefits = "Isolates chest muscles|Improves muscle definition|Good finisher exercise"
                },
                new()
                {
                    CategoryId = categoryIds["Chest"],
                    Name = "Chest Dip",
                    Equipment = "Dip Bars",
                    Difficulty = "Intermediate",
                    PrimaryMuscles = "Lower Pectoralis Major",
                    SecondaryMuscles = "Triceps, Anterior Deltoid",
                    Description = "A bodyweight pressing exercise performed on parallel bars that emphasizes the lower chest.",
                    Instructions = "Grip bars and lift body|Lean torso forward|Lower until shoulders stretch|Press back up to start",
                    CommonMistakes = "Going too deep without control|Not leaning forward enough",
                    Benefits = "Builds lower chest|Improves tricep strength|Functional pushing strength"
                },

                // BACK
                new()
                {
                    CategoryId = categoryIds["Back"],
                    Name = "Deadlift",
                    Equipment = "Barbell",
                    Difficulty = "Advanced",
                    PrimaryMuscles = "Erector Spinae, Glutes",
                    SecondaryMuscles = "Hamstrings, Lats, Traps",
                    Description = "A full-body compound lift that involves lifting a loaded barbell from the ground to hip level.",
                    Instructions = "Stand with feet hip-width under the bar|Hinge and grip the bar|Drive through heels and stand up|Lower with control",
                    CommonMistakes = "Rounding the lower back|Bar drifting away from body|Hyperextending at lockout",
                    Benefits = "Builds total body strength|Improves posterior chain|Increases grip strength"
                },
                new()
                {
                    CategoryId = categoryIds["Back"],
                    Name = "Pull Up",
                    Equipment = "Pull-up Bar",
                    Difficulty = "Intermediate",
                    PrimaryMuscles = "Latissimus Dorsi",
                    SecondaryMuscles = "Biceps, Rear Deltoid",
                    Description = "A bodyweight vertical pulling exercise that builds back width and pulling strength.",
                    Instructions = "Grip bar wider than shoulders|Pull body upward until chin clears bar|Lower with control",
                    CommonMistakes = "Using momentum (kipping)|Partial range of motion",
                    Benefits = "Builds back width|Improves grip and pulling strength|Functional bodyweight strength"
                },
                new()
                {
                    CategoryId = categoryIds["Back"],
                    Name = "Lat Pulldown",
                    Equipment = "Cable Machine",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Latissimus Dorsi",
                    SecondaryMuscles = "Biceps, Rear Deltoid",
                    Description = "A machine-based pulling exercise that mimics a pull-up, ideal for building lat strength.",
                    Instructions = "Sit and grip bar wider than shoulders|Pull bar down to upper chest|Control the bar back up",
                    CommonMistakes = "Leaning back excessively|Using momentum",
                    Benefits = "Builds back width|Good pull-up progression exercise|Adjustable resistance"
                },
                new()
                {
                    CategoryId = categoryIds["Back"],
                    Name = "Barbell Row",
                    Equipment = "Barbell",
                    Difficulty = "Intermediate",
                    PrimaryMuscles = "Latissimus Dorsi, Rhomboids",
                    SecondaryMuscles = "Biceps, Rear Deltoid",
                    Description = "A horizontal pulling exercise that builds back thickness using a barbell.",
                    Instructions = "Hinge forward holding barbell|Pull bar toward lower chest/upper abdomen|Lower with control",
                    CommonMistakes = "Standing too upright|Using momentum to jerk the weight up",
                    Benefits = "Builds back thickness|Improves posture|Strengthens pulling muscles"
                },
                new()
                {
                    CategoryId = categoryIds["Back"],
                    Name = "Seated Row",
                    Equipment = "Cable Machine",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Rhomboids, Latissimus Dorsi",
                    SecondaryMuscles = "Biceps, Rear Deltoid",
                    Description = "A seated horizontal pulling exercise using a cable machine, good for back thickness.",
                    Instructions = "Sit with feet braced|Grip handle and pull toward torso|Squeeze shoulder blades|Return with control",
                    CommonMistakes = "Rounding the back|Using too much momentum",
                    Benefits = "Builds back thickness|Improves posture|Easier on lower back than free weights"
                },

                // LEGS
                new()
                {
                    CategoryId = categoryIds["Legs"],
                    Name = "Squat",
                    Equipment = "Barbell",
                    Difficulty = "Intermediate",
                    PrimaryMuscles = "Quadriceps, Glutes",
                    SecondaryMuscles = "Hamstrings, Core",
                    Description = "A foundational compound lower body exercise that builds strength across the entire leg and core.",
                    Instructions = "Bar on upper back|Feet shoulder-width apart|Lower hips until thighs are parallel|Drive back up through heels",
                    CommonMistakes = "Knees caving inward|Heels lifting off ground|Insufficient depth",
                    Benefits = "Builds leg and glute strength|Improves core stability|Foundational strength movement"
                },
                new()
                {
                    CategoryId = categoryIds["Legs"],
                    Name = "Leg Press",
                    Equipment = "Leg Press Machine",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Quadriceps, Glutes",
                    SecondaryMuscles = "Hamstrings",
                    Description = "A machine-based pressing movement for the legs that allows heavy loading with reduced spinal stress.",
                    Instructions = "Sit in machine with feet on platform|Lower platform toward chest|Press back up without locking knees",
                    CommonMistakes = "Locking knees aggressively|Lowering too far causing lower back rounding",
                    Benefits = "Builds leg strength|Reduced spinal loading vs squats|Good for high volume training"
                },
                new()
                {
                    CategoryId = categoryIds["Legs"],
                    Name = "Romanian Deadlift",
                    Equipment = "Barbell",
                    Difficulty = "Intermediate",
                    PrimaryMuscles = "Hamstrings, Glutes",
                    SecondaryMuscles = "Erector Spinae",
                    Description = "A hip-hinge movement that targets the hamstrings and glutes with minimal knee bend.",
                    Instructions = "Hold bar at hip level|Hinge at hips keeping back flat|Lower bar along legs|Drive hips forward to stand",
                    CommonMistakes = "Rounding the back|Bending knees too much (turns it into a squat)",
                    Benefits = "Builds hamstring strength|Improves hip hinge mechanics|Reduces injury risk in other lifts"
                },
                new()
                {
                    CategoryId = categoryIds["Legs"],
                    Name = "Leg Curl",
                    Equipment = "Leg Curl Machine",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Hamstrings",
                    SecondaryMuscles = "Calves",
                    Description = "An isolation exercise targeting the hamstrings using a machine.",
                    Instructions = "Lie or sit in machine|Curl pad toward glutes|Lower with control",
                    CommonMistakes = "Using momentum|Lifting hips off the pad",
                    Benefits = "Isolates hamstrings|Good for injury prevention|Improves muscle balance with quads"
                },
                new()
                {
                    CategoryId = categoryIds["Legs"],
                    Name = "Calf Raise",
                    Equipment = "Calf Raise Machine",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Gastrocnemius, Soleus",
                    SecondaryMuscles = string.Empty,
                    Description = "An isolation movement for the calves performed by raising the heels against resistance.",
                    Instructions = "Stand with balls of feet on platform|Lower heels for a stretch|Raise heels as high as possible|Lower with control",
                    CommonMistakes = "Using momentum|Partial range of motion",
                    Benefits = "Builds calf size and strength|Improves ankle stability|Quick to add to any leg day"
                },

                // SHOULDERS
                new()
                {
                    CategoryId = categoryIds["Shoulders"],
                    Name = "Shoulder Press",
                    Equipment = "Barbell or Dumbbells",
                    Difficulty = "Intermediate",
                    PrimaryMuscles = "Deltoids",
                    SecondaryMuscles = "Triceps, Upper Chest",
                    Description = "A vertical pressing movement that builds overall shoulder strength and size.",
                    Instructions = "Hold weight at shoulder level|Press overhead until arms extend|Lower with control",
                    CommonMistakes = "Excessive lower back arch|Flaring elbows too wide too fast",
                    Benefits = "Builds shoulder strength|Improves overhead stability|Functional pressing power"
                },
                new()
                {
                    CategoryId = categoryIds["Shoulders"],
                    Name = "Lateral Raise",
                    Equipment = "Dumbbells",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Lateral Deltoid",
                    SecondaryMuscles = string.Empty,
                    Description = "An isolation exercise that targets the side deltoid for shoulder width.",
                    Instructions = "Hold dumbbells at sides|Raise arms out to shoulder height|Lower with control",
                    CommonMistakes = "Using momentum/swinging|Raising above shoulder height",
                    Benefits = "Builds shoulder width|Improves shoulder definition|Low equipment requirement"
                },
                new()
                {
                    CategoryId = categoryIds["Shoulders"],
                    Name = "Front Raise",
                    Equipment = "Dumbbells",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Anterior Deltoid",
                    SecondaryMuscles = string.Empty,
                    Description = "An isolation exercise targeting the front of the shoulder.",
                    Instructions = "Hold dumbbells in front of thighs|Raise arms forward to shoulder height|Lower with control",
                    CommonMistakes = "Using momentum|Raising too high",
                    Benefits = "Targets front deltoid|Improves shoulder symmetry|Simple to perform"
                },
                new()
                {
                    CategoryId = categoryIds["Shoulders"],
                    Name = "Rear Delt Fly",
                    Equipment = "Dumbbells",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Posterior Deltoid",
                    SecondaryMuscles = "Rhomboids",
                    Description = "An isolation movement for the rear deltoids, important for shoulder health and posture.",
                    Instructions = "Hinge forward holding dumbbells|Raise arms out to sides|Squeeze shoulder blades|Lower with control",
                    CommonMistakes = "Using momentum|Standing too upright",
                    Benefits = "Improves posture|Balances shoulder development|Reduces injury risk"
                },

                // ARMS - BICEPS
                new()
                {
                    CategoryId = categoryIds["Arms"],
                    Name = "Barbell Curl",
                    Equipment = "Barbell",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Biceps Brachii",
                    SecondaryMuscles = "Forearms",
                    Description = "A classic isolation exercise for building bicep size and strength.",
                    Instructions = "Hold bar with underhand grip|Curl bar toward shoulders|Lower with control",
                    CommonMistakes = "Swinging the torso|Using momentum",
                    Benefits = "Builds bicep size|Improves arm strength|Simple and effective"
                },
                new()
                {
                    CategoryId = categoryIds["Arms"],
                    Name = "Hammer Curl",
                    Equipment = "Dumbbells",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Brachialis, Biceps Brachii",
                    SecondaryMuscles = "Forearms",
                    Description = "A curl variation performed with a neutral grip, targeting the brachialis and forearms.",
                    Instructions = "Hold dumbbells with neutral grip|Curl toward shoulders|Lower with control",
                    CommonMistakes = "Swinging the weight|Using too much momentum",
                    Benefits = "Builds forearm and brachialis size|Improves grip strength|Reduces wrist strain"
                },
                new()
                {
                    CategoryId = categoryIds["Arms"],
                    Name = "Preacher Curl",
                    Equipment = "Preacher Bench",
                    Difficulty = "Intermediate",
                    PrimaryMuscles = "Biceps Brachii",
                    SecondaryMuscles = "Forearms",
                    Description = "A curl performed on an angled bench that isolates the biceps by eliminating swing.",
                    Instructions = "Rest arms on preacher bench|Curl weight upward|Lower with control without full lockout",
                    CommonMistakes = "Fully extending and relaxing at the bottom|Using momentum",
                    Benefits = "Strict bicep isolation|Reduces cheating in the movement|Good for muscle definition"
                },

                // ARMS - TRICEPS
                new()
                {
                    CategoryId = categoryIds["Arms"],
                    Name = "Tricep Pushdown",
                    Equipment = "Cable Machine",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Triceps Brachii",
                    SecondaryMuscles = string.Empty,
                    Description = "A cable isolation exercise for the triceps performed by pushing a bar or rope downward.",
                    Instructions = "Grip cable attachment at chest height|Push down until arms extend|Return with control",
                    CommonMistakes = "Using shoulders to push|Flaring elbows out",
                    Benefits = "Isolates triceps|Improves arm definition|Easy to progressively overload"
                },
                new()
                {
                    CategoryId = categoryIds["Arms"],
                    Name = "Skull Crusher",
                    Equipment = "Barbell or EZ Bar",
                    Difficulty = "Intermediate",
                    PrimaryMuscles = "Triceps Brachii",
                    SecondaryMuscles = string.Empty,
                    Description = "A lying tricep extension exercise that builds tricep mass and strength.",
                    Instructions = "Lie on bench holding bar above chest|Lower bar toward forehead by bending elbows|Extend arms back to start",
                    CommonMistakes = "Flaring elbows out|Using too much weight and losing control",
                    Benefits = "Builds tricep mass|Improves pressing strength|Effective isolation movement"
                },
                new()
                {
                    CategoryId = categoryIds["Arms"],
                    Name = "Overhead Tricep Extension",
                    Equipment = "Dumbbell",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Triceps Brachii (long head)",
                    SecondaryMuscles = string.Empty,
                    Description = "An overhead isolation movement that emphasizes the long head of the triceps.",
                    Instructions = "Hold dumbbell overhead with both hands|Lower behind head by bending elbows|Extend back to start",
                    CommonMistakes = "Flaring elbows out wide|Arching the lower back",
                    Benefits = "Targets long head of triceps|Improves overhead stability|Good stretch-focused exercise"
                },

                // CORE
                new()
                {
                    CategoryId = categoryIds["Core"],
                    Name = "Plank",
                    Equipment = "Bodyweight",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Rectus Abdominis, Transverse Abdominis",
                    SecondaryMuscles = "Shoulders, Glutes",
                    Description = "An isometric core exercise that builds stability and endurance.",
                    Instructions = "Hold forearm plank position|Keep body in straight line|Engage core and hold",
                    CommonMistakes = "Hips sagging|Hips too high",
                    Benefits = "Builds core stability|Improves posture|No equipment needed"
                },
                new()
                {
                    CategoryId = categoryIds["Core"],
                    Name = "Leg Raise",
                    Equipment = "Bodyweight",
                    Difficulty = "Intermediate",
                    PrimaryMuscles = "Lower Rectus Abdominis",
                    SecondaryMuscles = "Hip Flexors",
                    Description = "A core exercise that targets the lower abs by raising the legs while lying down or hanging.",
                    Instructions = "Lie flat or hang from bar|Raise legs to 90 degrees|Lower with control",
                    CommonMistakes = "Using momentum|Arching the lower back",
                    Benefits = "Targets lower abs|Improves hip flexor strength|Scalable difficulty"
                },
                new()
                {
                    CategoryId = categoryIds["Core"],
                    Name = "Crunch",
                    Equipment = "Bodyweight",
                    Difficulty = "Beginner",
                    PrimaryMuscles = "Rectus Abdominis",
                    SecondaryMuscles = string.Empty,
                    Description = "A classic core exercise that targets the abdominal muscles through spinal flexion.",
                    Instructions = "Lie on back with knees bent|Curl shoulders off the ground|Lower with control",
                    CommonMistakes = "Pulling on the neck|Using momentum",
                    Benefits = "Builds ab strength|No equipment needed|Easy to scale"
                }
            };
        }
    }
}