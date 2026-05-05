using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Hotel_System_version2_
{
    // ============================================================
    //  CLASS: Guest
    // ============================================================
    class Guest
    {
        // Static field – counts every Guest object ever created
        private static int totalGuestsCreated = 0;

        // Private fields
        private string nationalID;
        private string fullName;
        private int totalBookingsMade = 0;   // NEW


        // Read-only property – NationalID cannot be changed after creation
        public string NationalID
        {
            get { return nationalID; }
        }

        public int TotalBookingsMade { get { return totalBookingsMade; } }  // NEW

        public void IncrementBookingCount()
        {
            totalBookingsMade++;
        }

        // Property with validation – rejects empty or null names
        public string FullName
        {
            get { return fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                    Console.WriteLine("Name must be at least 3 characters.");
                else
                    fullName = value;
            }


        }



        // Parameterized constructor
        public Guest(string name, string id)
        {
            FullName = name;   // uses the property (includes validation)
            nationalID = id;
            totalGuestsCreated++;
        }

        // Static method – returns the static counter
        public static int GetTotalGuestsCreated()
        {
            return totalGuestsCreated;
        }

        // Instance method – prints guest details
        public void DisplayInfo()
        {
            Console.WriteLine($"  Guest  : {FullName}  |  ID: {NationalID}");
        }
    }


    // ============================================================
    //  CLASS: Room
    // ============================================================
    class Room
    {
        // Private fields
        private int roomNumber;
        private string roomType;
        private bool isBooked;
        private decimal nightlyRate;   // NEW


        // Read-only properties
        public int RoomNumber { get { return roomNumber; } }
        public string RoomType { get { return roomType; } }
        public bool IsBooked { get { return isBooked; } }
        public decimal NightlyRate { get { return nightlyRate; } }  // NEW


        // Parameterized constructor
        public Room(int number, string type, decimal rate)
        {
            roomNumber = number;
            roomType = type;
            isBooked = false;
            nightlyRate = rate;   // NEW

        }

        // Books the room – returns false if already booked
        public bool Book()
        {
            if (isBooked)
                return false;
            isBooked = true;
            return true;
        }

        // Frees the room
        public void CancelBooking()
        {
            isBooked = false;
        }

        // Instance method – prints room details
        public void DisplayInfo()
        {
            string status = isBooked ? "Booked" : "Available";
            Console.WriteLine($"  Room {roomNumber}  |  Type: {roomType}  |  Status: {status}");
        }
    }


    // ============================================================
    //  CLASS: Booking
    // ============================================================
    class Booking
    {
        // Static field – auto-increments booking IDs starting at 1001
        private static int nextBookingID = 1001;

        // Private fields
        private int bookingID;
        private Guest guest;
        private Room room;
        private int nights;      // NEW
        private decimal totalCost;   // NEW

        // Read-only properties
        public int BookingID { get { return bookingID; } }
        public Guest Guest { get { return guest; } }
        public Room Room { get { return room; } }
        public int Nights { get { return nights; } }       // NEW
        public decimal TotalCost { get { return totalCost; } }    // NEW

        // Parameterized constructor
        public Booking(Guest guest, Room room ,int nights)
        {
            bookingID = nextBookingID++;   // assign then increment
            this.guest = guest;
            this.room = room;
            this.nights = nights;
            this.totalCost = room.NightlyRate * nights;  // calculated once here
        }

        // Instance method – prints booking summary
        public void DisplayInfo()
        {
            Console.WriteLine($"  Booking #{bookingID}  |  Guest: {guest.FullName}" +
                              $"  |  Room: {room.RoomNumber} ({room.RoomType})" +
                              $" | Nights: {nights} | Total: {totalCost:F3} OMR");
        }
    }


    // ============================================================
    //  CLASS: Hotel
    // ============================================================
    class Hotel
    {
        // Auto-implemented read-only property
        public string HotelName { get; private set; }

        // Private lists – all collections use List<T>
        private List<Guest> guests;
        private List<Room> rooms;
        private List<Booking> bookings;

        // Parameterized constructor
        public Hotel(string name)
        {
            HotelName = name;
            guests = new List<Guest>();
            rooms = new List<Room>();
            bookings = new List<Booking>();
        }

        private bool IsValidRoomType(string type)
        {
            return string.Equals(type, "Standard", StringComparison.OrdinalIgnoreCase)
                || string.Equals(type, "Deluxe", StringComparison.OrdinalIgnoreCase)
                || string.Equals(type, "Suite", StringComparison.OrdinalIgnoreCase);
        }

        private string NormalizeRoomType(string type)
        {
            if (string.Equals(type, "standard", StringComparison.OrdinalIgnoreCase)) return "Standard";
            if (string.Equals(type, "deluxe", StringComparison.OrdinalIgnoreCase)) return "Deluxe";
            return "Suite";
        }



        // ── GUEST METHODS ────────────────────────────────────────

        public void AddGuest(string name, string id)
        {
            Guest existing = guests.Find(g => g.NationalID == id);
            if (existing != null)
            {
                Console.WriteLine($"  A guest with ID '{id}' already exists.");
                return;
            }

            Guest guest = new Guest(name, id); // create once

            if (guest.FullName == null)        // check validation
            {
                Console.WriteLine(" Guest was not added due to invalid name.");
                return;
            }

            guests.Add(guest);                 // add once ✅
            Console.WriteLine($"  Guest '{name}' added successfully.");
        }


        public Guest FindGuest(string nationalID)
        {
            return guests.Find(g => g.NationalID == nationalID);
        }

        // ── ROOM METHODS ─────────────────────────────────────────

        public void AddRoom(int number, string type, decimal rate)  
        {
            Room existing = rooms.Find(r => r.RoomNumber == number);
            if (existing != null)
            {
                Console.WriteLine($"  Room {number} already exists.");
                return;
            }

            if (!IsValidRoomType(type))       
            {
                Console.WriteLine(" Invalid room type. Use: Standard, Deluxe, or Suite.");
                return;
            }

            string normalizedType = NormalizeRoomType(type);
            rooms.Add(new Room(number, normalizedType, rate));  
            Console.WriteLine($"  Room {number} ({normalizedType}) added successfully.");
        }


        public void DisplayAvailableRooms()
        {
            Console.WriteLine("\n  --- Available Rooms ---");
            bool found = false;
            foreach (Room r in rooms)
            {
                if (!r.IsBooked)
                {
                    r.DisplayInfo();
                    found = true;
                }
            }
            if (!found) Console.WriteLine("  No available rooms.");
        }

        public void DisplayAvailableRoomsByType(string type)
        {
            Console.WriteLine($"\n --- Available {type} Rooms ---");
            bool found = false;

            foreach (Room r in rooms)
            {
                if (!r.IsBooked && string.Equals(r.RoomType, type, StringComparison.OrdinalIgnoreCase))
                {
                    r.DisplayInfo();
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine($" No available {type} rooms.");
        }
        public void DisplayAllGuests()
        {
            Console.WriteLine("\n --- All Registered Guests ---");

            if (guests.Count == 0)
            {
                Console.WriteLine(" No guests registered yet.");
                return;
            }

            foreach (Guest g in guests)
                g.DisplayInfo();

            Console.WriteLine($" Total registered guests: {guests.Count}");
        }

        public void DisplayBookedRooms()
        {
            Console.WriteLine("\n  --- Booked Rooms ---");
            if (bookings.Count == 0)
            {
                Console.WriteLine("  No active bookings.");
                return;
            }
            foreach (Booking b in bookings)
                b.DisplayInfo();
        }

        // ── BOOKING METHODS ───────────────────────────────────────

        public void BookRoom(string nationalID, int roomNumber,int nights)
        {
            // Find guest
            Guest guest = FindGuest(nationalID);
            if (guest == null)
            {
                Console.WriteLine("  Guest not found.");
                return;
            }

            // Find room
            Room room = rooms.Find(r => r.RoomNumber == roomNumber);
            if (room == null)
            {
                Console.WriteLine("  Room not found.");
                return;
            }

            // Try to book
            if (!room.Book())
            {
                Console.WriteLine($"  Room {roomNumber} is already booked.");
                return;
            }

            // Create booking
            Booking booking = new Booking(guest, room,nights);
            bookings.Add(booking);
            guest.IncrementBookingCount();   // NEW
            Console.WriteLine($"  Booking confirmed! Booking ID: {booking.BookingID}");
        }

        public void CancelBooking(int bookingID)
        {
            // Find the booking
            Booking booking = bookings.Find(b => b.BookingID == bookingID);
            if (booking == null)
            {
                Console.WriteLine("  Booking not found.");
                return;
            }



            // NEW: print summary BEFORE removing
            Console.WriteLine(" --- Cancellation Summary ---");
            Console.WriteLine($" Guest  : {booking.Guest.FullName}");
            Console.WriteLine($" Room   : {booking.Room.RoomNumber} | Nights: {booking.Nights}");
            Console.WriteLine($" Cost   : {booking.TotalCost:F3} OMR");

            // Free the room and remove the booking
            booking.Room.CancelBooking();
            bookings.RemoveAll(b => b.BookingID == bookingID);
            Console.WriteLine($"  Booking #{bookingID} cancelled. Room {booking.Room.RoomNumber} is now available.");
        }

        public void SearchGuestBookings(string nationalID)
        {
            Guest guest = FindGuest(nationalID);
            if (guest == null)
            {
                Console.WriteLine("  Guest not found.");
                return;
            }

            guest.DisplayInfo();
            Console.WriteLine("  Active bookings:");

            bool found = false;
            foreach (Booking b in bookings)
            {
                if (b.Guest.NationalID == nationalID)
                {
                    b.DisplayInfo();
                    found = true;
                }
            }
            if (!found) Console.WriteLine("  No active bookings for this guest.");
        }

        public void FindMostExpensiveBooking()
        {
            Booking max = null;  // start with nothing

            foreach (Booking b in bookings)
            {
                if (max == null || b.TotalCost > max.TotalCost)
                    max = b;  // this one is better, update max
            }

            Console.WriteLine("\n --- Most Expensive Booking ---");
            if (max != null)
                max.DisplayInfo();
            else
                Console.WriteLine(" No active bookings.");
        }



        // ── REPORT ────────────────────────────────────────────────

        public void DisplayStatistics()
        {
            int totalRooms = rooms.Count;
            int bookedRooms = bookings.Count;
            int availableRooms = totalRooms - bookedRooms;

            // NEW: calculate revenue
            decimal totalRevenue = 0;
            foreach (Booking b in bookings)
                totalRevenue += b.TotalCost;

            decimal avgCost = bookings.Count > 0 ? totalRevenue / bookings.Count : 0;

            Console.WriteLine("\n  ====== Hotel Statistics ======");
            Console.WriteLine($"  Hotel Name        : {HotelName}");
            Console.WriteLine($"  Registered Guests : {guests.Count}");
            Console.WriteLine($"  Total Rooms       : {totalRooms}");
            Console.WriteLine($"  Booked Rooms      : {bookedRooms}");
            Console.WriteLine($"  Available Rooms   : {availableRooms}");
            Console.WriteLine($"  Total Guests Ever : {Guest.GetTotalGuestsCreated()}");
            Console.WriteLine($" Total Revenue    : {totalRevenue:F3} OMR");   // NEW
            Console.WriteLine($" Avg Cost/Booking : {avgCost:F3} OMR");        // NEW
            Console.WriteLine("  ==============================");
        }
    }


    // ============================================================
    //  CLASS: Program  (Main Menu)
    // ============================================================
    class Program
    {
        static void Main(string[] args)
        {
            Hotel hotel = new Hotel("Grand Azure");
            int choice;

            do
            {
                Console.WriteLine("1.  Add Guest");
                Console.WriteLine("2.  Add Room");
                Console.WriteLine("3.  Book a Room");
                Console.WriteLine("4.  Cancel Booking");
                Console.WriteLine("5.  Display Available Rooms");
                Console.WriteLine("6.  Display Booked Rooms");
                Console.WriteLine("7.  Search Guest by National ID");
                Console.WriteLine("8.  Show Hotel Statistics");
                Console.WriteLine("9.  Filter Rooms by Type");        // ✅ add
                Console.WriteLine("10. Display All Guests");           // ✅ add
                Console.WriteLine("11. Most Expensive Booking");       // ✅ add
                Console.WriteLine("12. Guest Lifetime Bookings");      // ✅ add
                Console.WriteLine("0.  Exit");

                // Safe parse – handles non-numeric input
                int.TryParse(Console.ReadLine(), out choice);

                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        Console.Write("  Enter guest name: ");
                        string name = Console.ReadLine();
                        Console.Write("  Enter National ID: ");
                        string id = Console.ReadLine();
                        hotel.AddGuest(name, id);
                        break;

                    case 2:
                        Console.Write("  Enter room number: ");
                        int.TryParse(Console.ReadLine(), out int roomNum);
                        Console.Write("  Enter room type (Standard / Deluxe / Suite): ");
                        string roomType = Console.ReadLine();
                        Console.Write(" Enter nightly rate (OMR): ");   // NEW
                        decimal.TryParse(Console.ReadLine(), out decimal rate);

                        hotel.AddRoom(roomNum, roomType,rate);
                        break;

                    case 3:
                        Console.Write("  Enter guest National ID: ");
                        string guestID = Console.ReadLine();
                        Console.Write("  Enter room number: ");
                        int.TryParse(Console.ReadLine(), out int bookRoomNum);
                        Console.Write(" Enter number of nights: ");     // NEW
                        int.TryParse(Console.ReadLine(), out int nights);
                        hotel.BookRoom(guestID, bookRoomNum,nights);
                        break;

                    case 4:
                        Console.Write("  Enter Booking ID: ");
                        int.TryParse(Console.ReadLine(), out int bookingID);
                        hotel.CancelBooking(bookingID);
                        break;

                    case 5:
                        hotel.DisplayAvailableRooms();
                        break;

                    case 6:
                        hotel.DisplayBookedRooms();
                        break;

                    case 7:
                        Console.Write("  Enter National ID to search: ");
                        string searchID = Console.ReadLine();
                        hotel.SearchGuestBookings(searchID);
                        break;

                    case 8:
                        hotel.DisplayStatistics();
                        break;

                    case 9:
                        Console.Write(" Enter room type to filter (Standard / Deluxe / Suite): ");
                        string filterType = Console.ReadLine();
                        hotel.DisplayAvailableRoomsByType(filterType);
                        break;

                    case 10:
                        hotel.DisplayAllGuests();
                        break;

                    case 11:
                        hotel.FindMostExpensiveBooking();
                        break;

                    case 12:
                        Console.Write(" Enter National ID: ");
                        string lifeID = Console.ReadLine();
                        Guest foundGuest = hotel.FindGuest(lifeID);
                        if (foundGuest == null)
                            Console.WriteLine(" Guest not found.");
                        else
                        {
                            foundGuest.DisplayInfo();
                            Console.WriteLine($" Total bookings ever made: {foundGuest.TotalBookingsMade}");
                        }
                        break;

                    case 0:
                        Console.WriteLine("  Goodbye!");
                        break;

                    default:
                        Console.WriteLine("  Invalid choice. Please try again.");
                        break;
                }

            } while (choice != 0);
        }
    }
}


