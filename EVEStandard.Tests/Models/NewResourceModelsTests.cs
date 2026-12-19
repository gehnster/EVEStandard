using System.Text.Json;
using EVEStandard.Models;
using Xunit;

namespace EVEStandard.Models.Tests
{
    /// <summary>
    /// Deserialization tests for the Cosmetics, Military Campaigns, Paragon Hub, and Meta models,
    /// including the oneOf "tagged union" fields flattened to nullable variant properties.
    /// </summary>
    public class NewResourceModelsTests
    {
        [Fact]
        public void CosmeticsSkinr_DeserializesLayoutAndSlotConfigurationUnions()
        {
            var json = @"{
                ""creator_id"": 123456789,
                ""id"": ""skinr-uuid"",
                ""line"": ""Nova"",
                ""name"": ""Nova SKINR"",
                ""ship_type_id"": 587,
                ""tier"": { ""level"": 2 },
                ""layout"": {
                    ""pattern_blend_mode"": ""normal"",
                    ""slots"": [
                        {
                            ""id"": 1,
                            ""configuration"": { ""nanocoating"": { ""id"": 67890 } }
                        },
                        {
                            ""id"": 2,
                            ""configuration"": {
                                ""pattern"": {
                                    ""id"": 54321,
                                    ""configuration"": {
                                        ""mirrored"": true,
                                        ""projection"": { ""slot1"": true, ""slot2"": false, ""slot3"": true, ""slot4"": false },
                                        ""transform"": {
                                            ""position"": { ""x"": 1.5, ""y"": 2.5, ""z"": 3.5 },
                                            ""rotation"": { ""w"": 1.0, ""x"": 0.0, ""y"": 0.0, ""z"": 0.0 },
                                            ""scaling"": { ""x"": 1.0, ""y"": 1.0, ""z"": 1.0 }
                                        }
                                    }
                                }
                            }
                        }
                    ]
                }
            }";

            var result = JsonSerializer.Deserialize<CosmeticsSkinr>(json);

            Assert.NotNull(result);
            Assert.Equal(123456789, result.CreatorId);
            Assert.Equal("skinr-uuid", result.Id);
            Assert.Equal(2, result.Tier.Level);
            Assert.Equal(2, result.Layout.Slots.Count);
            Assert.NotNull(result.Layout.Slots[0].Configuration.Nanocoating);
            Assert.Null(result.Layout.Slots[0].Configuration.Pattern);
            Assert.Equal(67890, result.Layout.Slots[0].Configuration.Nanocoating.Id);
            Assert.Null(result.Layout.Slots[1].Configuration.Nanocoating);
            Assert.NotNull(result.Layout.Slots[1].Configuration.Pattern);
            var pattern = result.Layout.Slots[1].Configuration.Pattern.Configuration;
            Assert.True(pattern.Mirrored);
            Assert.True(pattern.Projection.Slot1);
            Assert.False(pattern.Projection.Slot2);
            Assert.Equal(1.5, pattern.Transform.Position.X);
            Assert.Equal(1.0, pattern.Transform.Rotation.W);
        }

        [Fact]
        public void CharactersCosmeticsSkinrComponents_DeserializesRunsUnion()
        {
            var json = @"{
                ""licenses"": [
                    { ""component_id"": 1, ""type"": ""nanocoating"", ""runs"": { ""remaining"": 5 } },
                    { ""component_id"": 2, ""type"": ""pattern"", ""runs"": { ""unlimited"": true } }
                ]
            }";

            var result = JsonSerializer.Deserialize<CharactersCosmeticsSkinrComponents>(json);

            Assert.NotNull(result);
            Assert.Equal(2, result.Licenses.Count);
            Assert.Equal(5, result.Licenses[0].Runs.Remaining);
            Assert.Null(result.Licenses[0].Runs.Unlimited);
            Assert.Null(result.Licenses[1].Runs.Remaining);
            Assert.True(result.Licenses[1].Runs.Unlimited);
        }

        [Fact]
        public void ParagonHubSkinr_DeserializesPriceAndTargetUnions()
        {
            var json = @"{
                ""cursor"": { ""after"": ""next"", ""before"": ""prev"" },
                ""listings"": [
                    {
                        ""id"": ""listing-1"",
                        ""created"": ""2026-01-01T00:00:00Z"",
                        ""expires"": ""2026-02-01T00:00:00Z"",
                        ""last_modified"": ""2026-01-02T00:00:00Z"",
                        ""price"": { ""isk"": 12345.5 },
                        ""quantity"": 3,
                        ""seller_id"": 42,
                        ""skinr_id"": ""skinr-1"",
                        ""state"": ""listed"",
                        ""target"": { ""character_id"": 42 }
                    },
                    {
                        ""id"": ""listing-2"",
                        ""created"": ""2026-01-01T00:00:00Z"",
                        ""expires"": ""2026-02-01T00:00:00Z"",
                        ""last_modified"": ""2026-01-02T00:00:00Z"",
                        ""price"": { ""plex"": 100 },
                        ""quantity"": 1,
                        ""seller_id"": 43,
                        ""skinr_id"": ""skinr-2"",
                        ""state"": ""sold_out"",
                        ""target"": { ""public"": true }
                    }
                ]
            }";

            var result = JsonSerializer.Deserialize<CharactersParagonHubSkinr>(json);

            Assert.NotNull(result);
            Assert.Equal("next", result.Cursor.After);
            Assert.Equal("prev", result.Cursor.Before);
            Assert.Equal(2, result.Listings.Count);
            Assert.Equal(12345.5, result.Listings[0].Price.Isk);
            Assert.Null(result.Listings[0].Price.Plex);
            Assert.Equal(42, result.Listings[0].Target.CharacterId);
            Assert.Null(result.Listings[0].Target.Public);
            Assert.Null(result.Listings[1].Price.Isk);
            Assert.Equal(100, result.Listings[1].Price.Plex);
            Assert.True(result.Listings[1].Target.Public);
        }

        [Fact]
        public void MilitaryCampaignsObjectivesListing_DeserializesCursorAndObjectives()
        {
            var json = @"{
                ""cursor"": { ""after"": ""a1"" },
                ""objectives"": [
                    {
                        ""id"": ""objective-1"",
                        ""finished"": null,
                        ""started"": ""2025-11-01T00:00:00Z"",
                        ""state"": ""Active"",
                        ""progress"": 50,
                        ""last_modified"": ""2025-11-02T00:00:00Z"",
                        ""participants"": { ""committed"": 1, ""contributors"": 2, ""total"": 4 }
                    }
                ]
            }";

            var result = JsonSerializer.Deserialize<MilitaryCampaignsObjectivesListing>(json);

            Assert.NotNull(result);
            Assert.Equal("a1", result.Cursor.After);
            var objective = Assert.Single(result.Objectives);
            Assert.Equal("Active", objective.State);
            Assert.Null(objective.Finished);
            Assert.NotNull(objective.Started);
            Assert.Equal(2, objective.Participants.Contributors);
        }

        [Fact]
        public void MetaNameAndStatus_Deserialize()
        {
            var nameJson = @"{
                ""current"": ""EVE Spring Inebriation (ESI)"",
                ""history"": [ { ""date"": ""2026-04-01"", ""name"": ""EVE Spring Inebriation (ESI)"" } ]
            }";
            var statusJson = @"{
                ""routes"": [ { ""method"": ""GET"", ""path"": ""/meta/name/"", ""status"": ""OK"" } ]
            }";

            var name = JsonSerializer.Deserialize<MetaName>(nameJson);
            var status = JsonSerializer.Deserialize<MetaStatus>(statusJson);

            Assert.Equal("EVE Spring Inebriation (ESI)", name.Current);
            Assert.Equal("2026-04-01", Assert.Single(name.History).Date);
            var route = Assert.Single(status.Routes);
            Assert.Equal("GET", route.Method);
            Assert.Equal("/meta/name/", route.Path);
            Assert.Equal("OK", route.Status);
        }

        [Fact]
        public void CorporationsProjectsListing_DeserializesCursorAndProjects()
        {
            var json = @"{
                ""cursor"": { ""after"": ""a1"", ""before"": ""b1"" },
                ""projects"": [
                    {
                        ""id"": ""project-uuid"",
                        ""last_modified"": ""2026-01-02T03:04:05Z"",
                        ""name"": ""Project Alpha"",
                        ""progress"": { ""current"": 5, ""desired"": 10 },
                        ""reward"": { ""initial"": 1000.5, ""remaining"": 500.25 },
                        ""state"": ""Active""
                    }
                ]
            }";

            var result = JsonSerializer.Deserialize<CorporationsProjectsListing>(json);

            Assert.NotNull(result);
            Assert.Equal("a1", result.Cursor.After);
            Assert.Equal("b1", result.Cursor.Before);
            var project = Assert.Single(result.Projects);
            Assert.Equal("project-uuid", project.Id);
            Assert.Equal("Project Alpha", project.Name);
            Assert.Equal("Active", project.State);
            Assert.Equal(5, project.Progress.Current);
            Assert.Equal(10, project.Progress.Desired);
            Assert.Equal(1000.5, project.Reward.Initial);
            Assert.Equal(500.25, project.Reward.Remaining);
        }
    }
}
