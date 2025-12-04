//Now that i understand queue, learning stack will feel natural. They are like twin siblings  both store collection of
//data - but they work in opposite directions
//Stack is a data structure that stores elements in a LAST IN, FIRST OUT(LIFO) order,
//MINI BACCKEND SIMULATION
//WE'LL SIMULATE 
//Queue: For User Request
//List(LinkedList) - for processed request log
//Stack - for undo (roll back of last actions)
//Dictionary - for users permission
// File + Json serialization - to persist the system state
using System;
using System.Globalization;
using System.Text.Json;
namespace BackendSimulation
{
    public class Request
    {
        public string Id { get; set; } //unique number or code for each request(like a ticket)
        public string User { get; set; } //who made the request
        public string Action {  get; set; } // what did they did(like login, edit, post)
        public DateTime TimeStamp { get; set; } = DateTime.Now; //record the current time

        public override string ToString()
        {
            return $"{TimeStamp:HH:mm:ss} | {User} - {Action} (ID: {Id})";
        }

    }
    //Min backend system combining multiple data structure 
    public class MiniBackendSystem //this is the brain of our mini backend. it's like the control center of small web
    {
        private Queue<Request> requestqueue = new Queue<Request>(); //FIFO job
        private LinkedList<Request> processedlog = new LinkedList<Request>(); //Dynamic list  of processed request
        private Stack<Request> undostack = new Stack<Request>(); //Undo recent operations
        private Dictionary<String, string> userRoles = new Dictionary<String, string>();  //Role Management(stores users and their roles)

        private string logFile = "backend_log.json"; //File name for saving everything

        public MiniBackendSystem()
        {
            userRoles["Amina"] = "Admin"; //This runs automatically when the system starts. it preload some users and their roles
            userRoles["Musa"] = "User";
            userRoles["Grace"] = "Editor";
        }
        //Add a new request to the queue
        public void EnqueueRequest(Request req) //This add a new request to the waiting line (the queue)
        {
            Console.WriteLine($"Queued: {req.User} - {req.Action}"); //It is like a customer joing the queue
            requestqueue.Enqueue(req);
        }

        public void ProcessNext()
        {
            if(requestqueue.Count == 0)
            {
                Console.WriteLine("No requests to process");
                return;
            }
            Request current = requestqueue.Dequeue(); //otherwise it takes the next request from the queue(Dequeu)
            processedlog.AddLast(current); //this is so that we remembered it was done
            undostack.Push(current); //we push it to understak so that we can undo later
            Console.WriteLine($"Processed: {current}"); //this prints that it is processed. which mimics how a backend handles job one by one
        }
        public void UndoLast()
        {
            if(undostack.Count == 0)
            {
                Console.WriteLine("No action to undo");
                return;
            }
            Request undone = undostack.Pop(); //Pop from the the most recent one) 
            processedlog.Remove(undone); //Remove it from the processed log and announced i as 
            Console.WriteLine($"Undone: {undone.User} - {undone.Action}");
        }

        public void DisplayLog()
        {
            Console.WriteLine("\n=== PROCESSED LOG ===");
            if(processedlog.Count == 0)
            {
                Console.WriteLine("No processed requests yet."); //This simply list everything that has been processed
                return;
            }
            foreach (var req in processedlog)
            {
                Console.WriteLine(req);
            }
        }
        public void DisplayQueue() //Show everything still in waiting line
        {
            Console.WriteLine("\n === Queued Request ===");
            if(requestqueue.Count == 0)
            {
                Console.WriteLine("Queue is empty");
                return;
            }
            foreach(var req in requestqueue)
            {
                Console.WriteLine(req);
            }
        }

        public void DisplayUsers() //Lists all registered users and their roles
        {
            Console.WriteLine(" === USER ROLES ===");
            
                foreach (var user in userRoles)
                {
                    Console.WriteLine($"{user.Key} {user.Value}");
                }
            
        }

        //Save log to JSON file
        public void SaveLog() //This converts the processed log list into JSON text
        {
            var json = JsonSerializer.Serialize(processedlog, new JsonSerializerOptions { WriteIndented = true});
            File.WriteAllText(logFile, json); //Writes it into a file(backend_log.json)
            Console.WriteLine($"\nLog saved to {logFile}"); //Tell us its saved successfully
        }

        public void LoadLog()
        {
            if(!File.Exists(logFile))
            {
                Console.WriteLine("No saved log found!");
                return;
            }


            var json = File.ReadAllText(logFile);
            var loaded = JsonSerializer.Deserialize<LinkedList<Request>>(json); //Turn it backed to a Linked of requests.
            if(loaded != null)
            {
                processedlog = loaded; //Replace the old log with the loaded one
                Console.WriteLine("Log restored from file.");
            } //that is how we restore data after restarting a server
        }
        class Program
        {
            static void Main(string[] args)
            {
                MiniBackendSystem backend = new MiniBackendSystem();
                Console.WriteLine("=== MINI BACKEND SYSTEM ===\n");

                backend.DisplayUsers();

                //Simulate incoming Request
                backend.EnqueueRequest(new Request { Id = "REQ001", User = "Amina", Action = "Create new user" });
                backend.EnqueueRequest(new Request { Id = "REQ002", User = "Musa", Action = "Submit report" });
                backend.EnqueueRequest(new Request { Id = "REQ003", User = "Grace", Action = "Edit Post" });

                backend.DisplayQueue();

                //Process request
                backend.ProcessNext();
                backend.ProcessNext();

                backend.DisplayLog();

                //Undo Last Operation
                backend.UndoLast();
                backend.DisplayLog();

                backend.SaveLog();

                //Load log (Simulate storing)
                backend.LoadLog();
                backend.DisplayLog();

                Console.WriteLine("\nSimulation Complete!");

                
            }
        }
    }

}
//Queue: job/tasks queue (like message queus in servers)
//Stack - Undo Operations/ rollback
//LinkedList = in memory transaction logs
//Dictionary = user role mapping 
//JSON file = persistent storage or API payloads
//