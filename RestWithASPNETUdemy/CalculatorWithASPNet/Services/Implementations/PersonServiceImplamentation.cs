using CalculatorWithASPNet.Model;
using System;

namespace CalculatorWithASPNet.Services.Implementations
{
    public class PersonServiceImplamentation : IPersonService
    {
        private volatile int count;

        public Person Create(Person person)
        {
            return person;
        }

        public void Delete(long id)
        {
            return;
        }

        public List<Person> FindAll()
        {
            var people = new List<Person>();

            for (int i = 0; i < 7; i++)
            {
                var person = MockPerson(i);

                people.Add(person);
            }
            return people;
        }

        public Person FindById(long id)
        {
            return new Person
            {
                Id = id,
                FirstName = "Rafael",
                LastName = "Santos",
                Address = "Rua A",
            };
        }
        public Person Update(Person person)
        {
            return person;
        }

        private Person MockPerson(int i)
        {
            return new Person
            {
                Id = IncrementAndGet(),
                FirstName = "Person Name " + i,
                LastName = "Person LastName " + i,
                Address = "Some Address " + i
            };
        }
        private long IncrementAndGet()
        {
            return System.Threading.Interlocked.Increment(ref count);
        }
    }
}
