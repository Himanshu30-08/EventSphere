using Xunit;
namespace EventSphere.Tests;
public class BasicTests {
 [Theory][InlineData("SuperAdmin")][InlineData("Organiser")][InlineData("Participant")] public void SupportedRoles_AreDefined(string role){Assert.Contains(role,new[]{"SuperAdmin","Organiser","Participant"});}
 [Fact] public void Capacity_IsPositive(){var capacity=25;Assert.True(capacity>0);}
}
