using System;

namespace StudentRegister
{
    /// <summary>
    /// Delegate invoked when a valid mark is added to a student.
    /// </summary>
    /// <param name="msg">Notification message describing the added mark.</param>
    public delegate void MarkHandler(string msg);

    /// <summary>
    /// Represents a course code and its credit value.
    /// </summary>
    public struct CourseCode
    {
        /// <summary>
        /// Gets the course identifier code.
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// Gets the credit count for the course.
        /// </summary>
        public int Credits { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseCode"/> struct.
        /// </summary>
        /// <param name="code">The course code.</param>
        /// <param name="credits">The number of credits.</param>
        public CourseCode(string code, int credits)
        {
            Code = code;
            Credits = credits;
        }

        /// <summary>
        /// Returns a formatted representation of the course.
        /// </summary>
        public override string ToString() => $"{Code} ({Credits} cr)";
    }

    /// <summary>
    /// Base abstract class representing a person.
    /// </summary>
    public abstract class Person
    {
        /// <summary>
        /// Protected backing field for the person's name.
        /// </summary>
        protected string name;

        /// <summary>
        /// Initializes a new instance of the <see cref="Person"/> class.
        /// </summary>
        /// <param name="name">The person's name.</param>
        protected Person(string name)
        {
            this.name = name;
        }

        /// <summary>
        /// Returns a description of the person.
        /// </summary>
        public abstract string Describe();
    }

    /// <summary>
    /// Represents a student derived from <see cref="Person"/>.
    /// </summary>
    public class Student : Person
    {
        private int _mark;

        /// <summary>
        /// Event raised once whenever a valid mark is assigned.
        /// </summary>
        public event MarkHandler OnMarkAdded;

        /// <summary>
        /// Gets or sets the student's mark (validated between 0 and 100).
        /// </summary>
        public int Mark
        {
            get => _mark;
            set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentOutOfRangeException(nameof(Mark), "Mark must be between 0 and 100.");
                }

                _mark = value;
                OnMarkAdded?.Invoke($"{name} received mark {_mark} for {Course}.");
            }
        }

        /// <summary>
        /// Gets the course associated with the student.
        /// </summary>
        public CourseCode Course { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Student"/> class.
        /// </summary>
        /// <param name="name">The student's name.</param>
        /// <param name="course">The student's course information.</param>
        public Student(string name, CourseCode course) : base(name)
        {
            Course = course;
        }

        /// <summary>
        /// Returns the student's name, course, and current mark.
        /// </summary>
        public override string Describe() => $"{name} | {Course} | Mark: {Mark}";
    }

    internal class Program
    {
        private static void Main()
        {
            MarkHandler logger = msg => Console.WriteLine($"[EVENT] {msg}");

            var course = new CourseCode("CPE317", 4);
            var s1 = new Student("Derya", course);
            var s2 = new Student("Elif", course);

            s1.OnMarkAdded += logger;
            s2.OnMarkAdded += logger;

            s1.Mark = 92;
            s2.Mark = 85;

            Console.WriteLine(s1.Describe());
            Console.WriteLine(s2.Describe());

            try
            {
                s1.Mark = 150;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Validation caught: {ex.Message}");
            }
        }
    }
}