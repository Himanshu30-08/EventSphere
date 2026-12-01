using System;
using EventSphere.Api.Models;
using Xunit;

namespace EventSphere.Tests;

public class BasicTests
{
    [Theory]
    [InlineData(Roles.SuperAdmin)]
    [InlineData(Roles.Organiser)]
    [InlineData(Roles.Participant)]
    public void SupportedRoles_AreDefined(string role)
    {
        Assert.Contains(role, new[] { Roles.SuperAdmin, Roles.Organiser, Roles.Participant });
    }

    [Fact]
    public void PasswordHash_VerifiesOnlyTheOriginalPassword()
    {
        const string password = "A-Strong-Test-Password-123!";
        var hash = BCrypt.Net.BCrypt.HashPassword(password);
        Assert.NotEqual(password, hash);
        Assert.True(BCrypt.Net.BCrypt.Verify(password, hash));
        Assert.False(BCrypt.Net.BCrypt.Verify("not-the-password", hash));
    }

    [Fact]
    public void BookingStatuses_IncludeTheExpectedLifecycleStates()
    {
        Assert.Equal(3, Enum.GetValues<BookingStatus>().Length);
        Assert.Contains(BookingStatus.Confirmed, Enum.GetValues<BookingStatus>());
        Assert.Contains(BookingStatus.Waitlisted, Enum.GetValues<BookingStatus>());
        Assert.Contains(BookingStatus.Cancelled, Enum.GetValues<BookingStatus>());
    }

    [Fact]
    public void EventStatuses_IncludeDraftPublishedCancelledAndCompleted()
    {
        Assert.Equal(4, Enum.GetValues<EventStatus>().Length);
        Assert.Contains(EventStatus.Draft, Enum.GetValues<EventStatus>());
        Assert.Contains(EventStatus.Published, Enum.GetValues<EventStatus>());
        Assert.Contains(EventStatus.Cancelled, Enum.GetValues<EventStatus>());
        Assert.Contains(EventStatus.Completed, Enum.GetValues<EventStatus>());
    }
}
