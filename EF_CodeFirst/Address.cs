using System.ComponentModel.DataAnnotations.Schema;

namespace EF_CodeFirst
{
    [ComplexType]

    public class Address
    {
        public string City { get; internal set; }
        public string Street { get; internal set; }
        public int HouseNumber { get; internal set; }
    }
}