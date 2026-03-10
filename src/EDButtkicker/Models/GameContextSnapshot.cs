// -----------------------------------------------------------------------
// NEW FILE: src/EDButtkicker/Models/GameContextSnapshot.cs
// A serializable snapshot of learned player behaviour
// -----------------------------------------------------------------------

namespace EDButtkicker.Models;

public class GameContextSnapshot
{
	// Behavioural learning
	public double PlayerAggressiveness { get; set; }
	public double PlayerCautiousness { get; set; }

	// Exploration stats
	public int SystemsVisited { get; set; }
	public int BodiesScanned { get; set; }

	// Event frequency history (what events the player triggers most)
	public Dictionary<string, int> RecentEventFrequency { get; set; } = new();

	// Time spent in each game state (key = GameState enum name)
	public Dictionary<string, TimeSpan> StateTimeSpent { get; set; } = new();

	// Last known state
	public string? LastKnownSystem { get; set; }
	public double LastHullIntegrity { get; set; } = 1.0;

	// Metadata
	public DateTime SavedAt { get; set; } = DateTime.UtcNow;
	public string Version { get; set; } = "1.0.0";
}
