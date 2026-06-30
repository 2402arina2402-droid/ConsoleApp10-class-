using System.Collections;

namespace ConsoleApp10_class_
{
    // task 1
    class Alphabet
    {
        private char[] letters =
        {
        'A','B','C','D','E','F','G','H','I','J','K','L','M','N','O','P','Q','R','S','T','U','V','W','X','Y','Z'
        };

        public char[] GetLetters()
        {
            return letters;
        }
    }

    // task 2
    class Apartment
    {
        private string[] residents;
        private int count;

        public Apartment()
        {
            residents = new string[10];
        }

        public void AddResident(string name)
        {
            residents[count] = name;
            count++;
        }

        public IEnumerator GetEnumerator()
        {
            return residents.GetEnumerator();
        }
    }

    class House
    {
        private Apartment[] apartments;
        private int count;

        public House()
        {
            apartments = new Apartment[10];
        }

        public void AddApartment(Apartment apartment)
        {
            apartments[count] = apartment;
            count++;
        }

        public IEnumerator GetEnumerator()
        {
            return apartments.GetEnumerator();
        }
    }

    // task 3
    class Car
    {
        public string Name;

        public Car(string name)
        {
            Name = name;
        }
    }

    class Garage
    {
        private Car[] cars;
        private int count;

        public Garage()
        {
            cars = new Car[10];
        }

        public void AddCar(Car car)
        {
            cars[count] = car;
            count++;
        }

        public IEnumerator GetEnumerator()
        {
            return cars.GetEnumerator();
        }
    }

    // task 4
    class Book
    {
        public string Title;
        public string Author;
        public int Year;
        public string Genre;

        public Book(string title, string author, int year, string genre)
        {
            Title = title;
            Author = author;
            Year = year;
            Genre = genre;
        }

        public override string ToString()
        {
            return $"{Title} - {Author} ({Year}) {Genre}";
        }
    }

    class EBook : Book
    {
        public string Format;

        public EBook(string title, string author, int year,
                     string genre, string format)
            : base(title, author, year, genre)
        {
            Format = format;
        }

        public override string ToString()
        {
            return base.ToString() + $" Format: {Format}";
        }
    }

    class Library<T> where T : Book
    {
        private T[] books;
        private int count;

        public Library()
        {
            books = new T[20];
        }

        public void AddBook(T book)
        {
            books[count] = book;
            count++;
        }

        public IEnumerator GetEnumerator()
        {
            return books.GetEnumerator();
        }

        public void FindByGenre(string genre)
        {
            foreach (T book in books)
            {
                if (book != null && book.Genre == genre)
                {
                    Console.WriteLine(book);
                }
            }
        }

        public void FindByYear(int year)
        {
            foreach (T book in books)
            {
                if (book != null && book.Year == year)
                {
                    Console.WriteLine(book);
                }
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // task 1
            Alphabet alphabet = new Alphabet();

            foreach (char c in alphabet.GetLetters())
            {
                Console.Write(c + " ");
            }

            // task 2
            Apartment apartment1 = new Apartment();
            apartment1.AddResident("Arina");
            apartment1.AddResident("Ivan");

            Apartment apartment2 = new Apartment();
            apartment2.AddResident("Olena");

            House house = new House();

            house.AddApartment(apartment1);
            house.AddApartment(apartment2);

            Console.WriteLine("House:");

            foreach (Apartment apartment in house)
            {
                if (apartment != null)
                {
                    Console.WriteLine("Apartment:");

                    foreach (string resident in apartment)
                    {
                        if (resident != null)
                        {
                            Console.WriteLine(resident);
                        }
                    }
                }
            }


            // task 3
            Garage garage = new Garage();

            garage.AddCar(new Car("BMW"));
            garage.AddCar(new Car("Audi"));
            garage.AddCar(new Car("Tesla"));

            Console.WriteLine("Garage:");

            foreach (Car car in garage)
            {
                if (car != null)
                {
                    Console.WriteLine(car.Name);
                }
            }

            // task 4
            Library<Book> library = new Library<Book>();

            library.AddBook(new Book("Harry Potter", "Rowling", 1997, "Fantasy"));
            library.AddBook(new Book("Sherlock Holmes", "Conan Doyle", 1892, "Detective"));

            Console.WriteLine("Books:");

            foreach (Book book in library)
            {
                if (book != null)
                {
                    Console.WriteLine(book);
                }
            }
            Console.WriteLine("Fantasy:");

            library.FindByGenre("Fantasy");
            Library<EBook> ebooks = new Library<EBook>();

            ebooks.AddBook(new EBook("C#", "Microsoft", 2023, "Programming", "PDF"));

            Console.WriteLine("Electronic books:");

            foreach (EBook book in ebooks)
            {
                if (book != null)
                {
                    Console.WriteLine(book);
                }
            }
        }
    }
}
