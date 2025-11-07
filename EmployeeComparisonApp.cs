using System;

namespace EmployeeComparisonApp
{
    // Employee class represents an employee with Id, FirstName, and LastName
    public class Employee
    {
        // Property for the employee's unique identifier
        public int Id { get; set; }

        // Property for the employee's first name
        public string FirstName { get; set; }

        // Property for the employee's last name
        public string LastName { get; set; }

        // Overload the "==" operator to compare two Employee objects by Id
        public static bool operator ==(Employee emp1, Employee emp2)
        {
            // If both are the same reference (or both null), they are equal
            if (ReferenceEquals(emp1, emp2))
                return true;

            // If either is null (but not both), they are not equal
            if (ReferenceEquals(emp1, null) || ReferenceEquals(emp2, null))
                return false;

            // Compare Ids for equality
            return emp1.Id == emp2.Id;
        }

        // Must overload "!=" whenever "==" is overloaded
        public static bool operator !=(Employee emp1, Employee emp2)
        {
            // Return the opposite of the "==" result
            return !(emp1 == emp2);
        }

        // Override Equals to match the operator overload
        public override bool Equals(object obj)
        {
            Employee other = obj as Employee;
            if (other == null)
                return false;

            return this.Id == other.Id;
        }

        // Override GetHashCode when Equals is overridden
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
