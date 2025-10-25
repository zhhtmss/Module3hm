namespace Module3hm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // task 1
            Console.WriteLine("=== Task 1: Square ===");
            PrintSquare(5, '*');

            //task 2
            Console.WriteLine("\n=== Task 2: Palindrome ===");
            Console.WriteLine($"1221: {IsPalindrome("1221")}");
            Console.WriteLine($"3443: {IsPalindrome("3443")}");
            Console.WriteLine($"7854: {IsPalindrome("7854")}");

            //task 3
            Console.WriteLine("\n=== Task 3: Array Filter ===");
            int[] original = { 1, 2, 6, -1, 88, 7, 6 };
            int[] filter = { 6, 88, 7 };
            int[] result = FilterArray(original, filter);
            Console.WriteLine("Original: " + ArrayToString(original));
            Console.WriteLine("Filter: " + ArrayToString(filter));
            Console.WriteLine("Result: " + ArrayToString(result));

            // task 4
            Console.WriteLine("\n=== Task 4: Website ===");
            Website site = new Website();
            site.InputData("Google", "https://www.google.com", "Search engine", "8.8.8.8");
            site.DisplayData();

            // task 5
            Console.WriteLine("\n=== Task 5: Magazine ===");
            Magazine magazine = new Magazine();
            magazine.InputData("National Geographic", 1888, "Science and nature magazine", "+1-800-123-4567", "contact@natgeo.com");
            magazine.DisplayData();

            // task 6
            Console.WriteLine("\n=== Task 6: Store ===");
            Store store = new Store();
            store.InputData("TechShop", "Kyiv, Main Street 1", "Electronics and gadgets", "+380-44-123-4567", "info@techshop.ua");
            store.DisplayData();

            //task 7
            Console.WriteLine("\n=== Task 7: Tank ===");
            Tank tank1 = new Tank(1000);
            Tank tank2 = new Tank(500, "Steel");
            Tank tank3 = new Tank(200, "Plastic", true);

            tank1.DisplayInfo();
            tank2.DisplayInfo();
            tank3.DisplayInfo();

            tank1.Fill(500);
            tank1.DisplayInfo();
            tank1.Empty(300);
            tank1.DisplayInfo();
        }
        //task1
        public static void PrintSquare(int sideLength, char symbol)
        {
            for (int i = 0; i < sideLength; i++)
            {
                for (int j = 0; j < sideLength; j++)
                {
                    Console.Write(symbol + " ");
                }
                Console.WriteLine();
            }
        }

        //task2
        public static bool IsPalindrome(string input)
        {
            int left = 0;
            int right = input.Length - 1;
            while (left < right)
            {
                if (input[left] != input[right])
                {
                    return false;
                }
                left++;
                right--;
            }
            return true;
        }

        //task3
        public static int[] FilterArray(int[] originalArray, int[] filterArray)
        {
            int count = 0;
            bool[] toKeep = new bool[originalArray.Length];

            for (int i = 0; i < originalArray.Length; i++)
            {
                bool found = false;
                for (int j = 0; j < filterArray.Length; j++)
                {
                    if (originalArray[i] == filterArray[j])
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    toKeep[i] = true;
                    count++;
                }
            }
            int[] resultArray = new int[count];
            int index = 0;
            for (int i = 0; i < originalArray.Length; i++)
            {
                if (toKeep[i])
                {
                    resultArray[index++] = originalArray[i];
                }
            }
            return resultArray;
        }
        public static string ArrayToString(int[] array)
        {
            return "[" + string.Join(", ", array) + "]";
        }
    }

    //task4
    public class Website
    {
        private string name;
        private string url;
        private string description;
        private string ipAddress;

        public Website() { }

        public Website(string name, string url, string description, string ipAddress)
        {
            this.name = name;
            this.url = url;
            this.description = description;
            this.ipAddress = ipAddress;
        }

        public void InputData(string name, string url, string description, string ipAddress)
        {
            this.name = name;
            this.url = url;
            this.description = description;
            this.ipAddress = ipAddress;
        }

        public void DisplayData()
        {
            Console.WriteLine("Name site: " + name);
            Console.WriteLine("Website path: " + url);
            Console.WriteLine("Describe site: " + description);
            Console.WriteLine("IP-address: " + ipAddress);
        }

        public string GetName() { return name; }
        public void SetName(string name) { this.name = name; }

        public string GetUrl() { return url; }
        public void SetUrl(string url) { this.url = url; }

        public string GetDescription() { return description; }
        public void SetDescription(string description) { this.description = description; }

        public string GetIpAddress() { return ipAddress; }
        public void SetIpAddress(string ipAddress) { this.ipAddress = ipAddress; }
    }

    //task5
    public class Magazine
    {
        private string name;
        private int foundationYear;
        private string description;
        private string phone;
        private string email;

        public Magazine() { }

        public Magazine(string name, int foundationYear, string description, string phone, string email)
        {
            this.name = name;
            this.foundationYear = foundationYear;
            this.description = description;
            this.phone = phone;
            this.email = email;
        }

        public void InputData(string name, int foundationYear, string description, string phone, string email)
        {
            this.name = name;
            this.foundationYear = foundationYear;
            this.description = description;
            this.phone = phone;
            this.email = email;
        }

        public void DisplayData()
        {
            Console.WriteLine("Magazine name: " + name);
            Console.WriteLine("Foundation year: " + foundationYear);
            Console.WriteLine("Description: " + description);
            Console.WriteLine("Contact phone: " + phone);
            Console.WriteLine("Contact email: " + email);
        }
        public string GetName() { return name; }
        public void SetName(string name) { this.name = name; }

        public int GetFoundationYear() { return foundationYear; }
        public void SetFoundationYear(int foundationYear) { this.foundationYear = foundationYear; }

        public string GetDescription() { return description; }
        public void SetDescription(string description) { this.description = description; }

        public string GetPhone() { return phone; }
        public void SetPhone(string phone) { this.phone = phone; }

        public string GetEmail() { return email; }
        public void SetEmail(string email) { this.email = email; }
    }

    //task6
    public class Store
    {
        private string name;
        private string address;
        private string description;
        private string phone;
        private string email;

        public Store() { }

        public Store(string name, string address, string description, string phone, string email)
        {
            this.name = name;
            this.address = address;
            this.description = description;
            this.phone = phone;
            this.email = email;
        }

        public void InputData(string name, string address, string description, string phone, string email)
        {
            this.name = name;
            this.address = address;
            this.description = description;
            this.phone = phone;
            this.email = email;
        }

        public void DisplayData()
        {
            Console.WriteLine("Store name: " + name);
            Console.WriteLine("Address: " + address);
            Console.WriteLine("Description: " + description);
            Console.WriteLine("Contact phone: " + phone);
            Console.WriteLine("Contact email: " + email);
        }
        public string GetName() { return name; }
        public void SetName(string name) { this.name = name; }

        public string GetAddress() { return address; }
        public void SetAddress(string address) { this.address = address; }

        public string GetDescription() { return description; }
        public void SetDescription(string description) { this.description = description; }

        public string GetPhone() { return phone; }
        public void SetPhone(string phone) { this.phone = phone; }

        public string GetEmail() { return email; }
        public void SetEmail(string email) { this.email = email; }
    }

    //task7
    public class Tank
    {
        private double volume;
        private string material;
        private double currentLevel;
        private bool isFull;

        public Tank(double volume)
        {
            this.volume = volume;
            this.material = "Unknown";
            this.currentLevel = 0;
            this.isFull = false;
        }

        public Tank(double volume, string material)
        {
            this.volume = volume;
            this.material = material;
            this.currentLevel = 0;
            this.isFull = false;
        }

        public Tank(double volume, string material, bool isFull)
        {
            this.volume = volume;
            this.material = material;
            this.isFull = isFull;
            this.currentLevel = isFull ? volume : 0;
        }

        public void Fill(double amount)
        {
            if (currentLevel + amount > volume)
            {
                Console.WriteLine($"Warning! Overflow. Can only add {volume - currentLevel} units");
                currentLevel = volume;
                isFull = true;
            }
            else
            {
                currentLevel += amount;
                if (currentLevel == volume)
                {
                    isFull = true;
                }
            }
        }
        public void Empty(double amount)
        {
            if (currentLevel - amount < 0)
            {
                Console.WriteLine($"Warning! Not enough liquid. Can only remove {currentLevel} units");
                currentLevel = 0;
                isFull = false;
            }
            else
            {
                currentLevel -= amount;
                isFull = false;
            }
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Tank: Volume={volume}, Material={material}, Current level={currentLevel}, Is full={isFull}");
        }
        public double GetVolume() { return volume; }
        public string GetMaterial() { return material; }
        public double GetCurrentLevel() { return currentLevel; }
        public bool GetIsFull() { return isFull; }
    }
}
