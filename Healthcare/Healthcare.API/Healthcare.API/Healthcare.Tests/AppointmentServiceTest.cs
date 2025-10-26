using System.Threading.Tasks;
using FluentAssertions;
using Healthcare.Application.DTOs;
using Healthcare.Application.Services;
using Healthcare.Domain.Entities;
using Healthcare.Domain.Repositories;
using Healthcare.Infrastructure.Repositories;
using Moq;

public class AppointmentServiceTests
{
    [Fact]
    public async Task Create_Should_Throw_When_Overlapping()
    {
        var apptRepo = new Mock<IRepository<Appointment>>();
        var docRepo = new Mock<IRepository<Doctor>>();

        docRepo.Setup(r => r.GetAsync(1)).ReturnsAsync(new Doctor { Id = 1, FullName = "Dr. M" });
        apptRepo.Setup(r => r.ListAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Appointment, bool>>>()))
                .ReturnsAsync(new List<Appointment> { new Appointment { DoctorId = 1, Start = DateTime.Today.AddHours(9), Duration = TimeSpan.FromMinutes(30) } });

        var svc = new AppointmentService(apptRepo.Object, docRepo.Object);

        var dto = new AppointmentDto(0, 1, DateTime.Today.AddHours(9).AddMinutes(10), 30, "John");
        await FluentActions.Invoking(() => svc.CreateAsync(dto))
            .Should().ThrowAsync<InvalidOperationException>();
    }
}
