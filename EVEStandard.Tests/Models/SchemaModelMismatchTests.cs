using System.Text.Json;
using EVEStandard.Models;
using Xunit;

namespace EVEStandard.Models.Tests
{
    /// <summary>
    /// Deserialization tests for model corrections identified in the schema audit.
    /// </summary>
    public class SchemaModelMismatchTests
    {
        [Fact]
        public void CorporationInfo_DeserializesNewFieldsAndTaxRates()
        {
            var json = @"{
                ""name"": ""Test Corp"",
                ""ticker"": ""TEST"",
                ""description"": ""A corporation"",
                ""ceo_id"": 123,
                ""home_station_id"": 60003760,
                ""shares"": 1000,
                ""member_count"": 10,
                ""war_eligible"": true,
                ""enlisted_faction_id"": 500001,
                ""friendly_fire"": ""legal"",
                ""state"": ""active"",
                ""type"": ""player_owned"",
                ""tax_rates"": { ""isk"": 10.5, ""loyalty_point"": 5.25 },
                ""palette"": { ""main_color"": ""#112233"", ""secondary_color"": ""#445566"" }
            }";

            var info = JsonSerializer.Deserialize<CorporationInfo>(json);

            Assert.Equal(500001, info.EnlistedFactionId);
            Assert.Equal("legal", info.FriendlyFire);
            Assert.Equal("active", info.State);
            Assert.Equal("player_owned", info.Type);
            Assert.Equal("Test Corp", info.Name);
            Assert.Equal(10.5, info.TaxRates.Isk);
            Assert.Equal(5.25, info.TaxRates.LoyaltyPoint);
            Assert.Equal("#112233", info.Palette.MainColor);
            Assert.Equal("#445566", info.Palette.SecondaryColor);
            Assert.Equal(60003760, info.HomeStationId);
            Assert.Equal(1000, info.Shares);
        }

        [Fact]
        public void StarbaseDetail_DeserializesRequiredFields()
        {
            var json = @"{
                ""attack_if_other_security_status_dropping"": true,
                ""fuels"": [ { ""quantity"": 5, ""type_id"": 4051 } ]
            }";

            var detail = JsonSerializer.Deserialize<StarbaseDetail>(json);

            Assert.True(detail.AttackIfOtherSecurityStatusDropping);
            var fuel = Assert.Single(detail.Fuels);
            Assert.Equal(5, fuel.Quantity);
            Assert.Equal(4051, fuel.TypeId);
        }

        [Fact]
        public void FactionWarCorporationLeaderboard_DeserializesCorporationIds()
        {
            var json = @"{
                ""kills"": { ""yesterday"": [ { ""corporation_id"": 98000001, ""amount"": 12 } ] },
                ""victory_points"": { ""active_total"": [ { ""corporation_id"": 98000002, ""amount"": 34 } ] }
            }";

            var board = JsonSerializer.Deserialize<FactionWarCorporationLeaderboard>(json);

            var kill = Assert.Single(board.Kills.Yesterday);
            Assert.Equal(98000001, kill.CorporationId);
            Assert.Equal(12, kill.Amount);
            var vp = Assert.Single(board.VictoryPoints.ActiveTotal);
            Assert.Equal(98000002, vp.CorporationId);
            Assert.Equal(34, vp.Amount);
        }

        [Fact]
        public void CorporationProjectDetail_DeserializesUpdatedNestedFieldsAndConfigurations()
        {
            var json = @"{
                ""id"": ""project-uuid"",
                ""name"": ""Project"",
                ""state"": ""Active"",
                ""last_modified"": ""2026-01-02T03:04:05Z"",
                ""details"": {
                    ""career"": ""Industrialist"",
                    ""description"": ""desc"",
                    ""created"": ""2026-01-01T00:00:00Z"",
                    ""finished"": ""2026-01-03T00:00:00Z""
                },
                ""creator"": { ""id"": 42, ""name"": ""Creator"" },
                ""progress"": { ""current"": 5, ""desired"": 10 },
                ""contribution"": {
                    ""participation_limit"": 100,
                    ""reward_per_contribution"": 1.5,
                    ""submission_limit"": 20,
                    ""submission_multiplier"": 2.0
                },
                ""reward"": { ""initial"": 1000.0, ""remaining"": 500.0 },
                ""configuration"": {
                    ""deliver_item"": {
                        ""docking_locations"": [ { ""station_id"": 60003760 } ],
                        ""items"": [ { ""type_id"": 34 } ],
                        ""office_id"": 1001
                    },
                    ""manufacture_item"": {
                        ""docking_locations"": [ { ""structure_id"": 1021000000001 } ],
                        ""items"": [ { ""group_id"": 25 } ],
                        ""owner"": ""Corporation""
                    },
                    ""ship_insurance"": {
                        ""conflict_type"": ""Pvp"",
                        ""identities"": [ { ""character_id"": 42 } ],
                        ""reimburse_implants"": true
                    },
                    ""unknown"": { ""data"": { ""foo"": ""bar"" }, ""type"": ""projectType"" }
                }
            }";

            var detail = JsonSerializer.Deserialize<CorporationProjectDetail>(json);

            Assert.Equal("Industrialist", detail.Details.Career);
            Assert.NotNull(detail.Details.Finished);
            Assert.Equal(42, detail.Creator.Id);
            Assert.Equal("Creator", detail.Creator.Name);
            Assert.Equal(5, detail.Progress.Current);
            Assert.Equal(10, detail.Progress.Desired);
            Assert.Equal(100, detail.Contribution.ParticipationLimit);
            Assert.Equal(1.5, detail.Contribution.RewardPerContribution);
            Assert.Equal(20, detail.Contribution.SubmissionLimit);
            Assert.Equal(2.0, detail.Contribution.SubmissionMultiplier);
            Assert.Equal(1000.0, detail.Reward.Initial);
            Assert.Equal(500.0, detail.Reward.Remaining);
            Assert.Equal(1001, detail.Configuration.DeliverItem.OfficeId);
            Assert.Single(detail.Configuration.DeliverItem.DockingLocations);
            Assert.Equal("Corporation", detail.Configuration.ManufactureItem.Owner);
            Assert.Equal("Pvp", detail.Configuration.ShipInsurance.ConflictType);
            Assert.True(detail.Configuration.ShipInsurance.ReimburseImplants);
            Assert.Equal("projectType", detail.Configuration.Unknown.Type);
            Assert.NotNull(detail.Configuration.Unknown.Data);
        }

        [Fact]
        public void ColonyAndMiscModels_UseDoubleAndRequiredTypes()
        {
            var colonyJson = @"{
                ""pins"": [
                    {
                        ""latitude"": 0.123456789,
                        ""longitude"": -0.987654321,
                        ""pin_id"": 1,
                        ""type_id"": 2,
                        ""extractor_details"": { ""head_radius"": 3.1415926535 }
                    }
                ],
                ""routes"": [
                    { ""route_id"": 1, ""source_pin_id"": 1, ""destination_pin_id"": 2, ""content_type_id"": 3, ""quantity"": 123.456 }
                ]
            }";
            var colony = JsonSerializer.Deserialize<ColonyLayout>(colonyJson);
            Assert.Equal(0.123456789, colony.Pins[0].Latitude, 9);
            Assert.Equal(-0.987654321, colony.Pins[0].Longitude, 9);
            Assert.Equal(3.1415926535, colony.Pins[0].ExtractorDetails.HeadRadius.Value, 10);
            Assert.Equal(123.456, colony.Routes[0].Quantity, 3);

            var status = JsonSerializer.Deserialize<Status>(@"{""vip"": true}");
            Assert.True(status.VIP);

            var attr = JsonSerializer.Deserialize<DogmaAttribute>(@"{""attribute_id"": 1, ""default_value"": 1.234567890123}");
            Assert.Equal(1.234567890123, attr.DefaultValue);
            var dynamicItem = JsonSerializer.Deserialize<DynamicItemDogmaAttribute>(@"{""attribute_id"": 1, ""value"": 1.234567890123}");
            Assert.Equal(1.234567890123, dynamicItem.Value);
        }
    }
}
