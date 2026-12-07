using GymManagementSystem.Entities.Enum;

namespace GymManagementSystem.Entities
{
    public abstract class GymUser :BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string phone { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; } = default!;


    }
}
