using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Threading.Tasks;
using EVEStandard.Models.API;
using Xunit;

namespace EVEStandard.API.Tests
{
    public class APIBaseTests
    {
        [Fact]
        public async Task ProcessResponse_MissingRateLimitHeaders_ShouldNotThrowException()
        {
            // Arrange - Create a response with error status but no rate limit headers
            var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("Test error message")
            };
            
            // Act & Assert - should not throw an exception
            var result = await InvokeProcessResponse(response);
            
            Assert.True(result.Error);
            Assert.Equal("Test error message", result.Message);
            Assert.Null(result.RateLimitGroup);
            Assert.Equal(0, result.RateLimitRemaining);
        }

        [Fact]
        public async Task ProcessResponse_WithRateLimitHeaders_ShouldParseCorrectly()
        {
            // Arrange - Create a response with error status and rate limit headers
            var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("Test error message")
            };
            response.Headers.Add("X-Ratelimit-Group", "char-location");
            response.Headers.Add("X-Ratelimit-Limit", "150/15m");
            response.Headers.Add("X-Ratelimit-Remaining", "50");
            response.Headers.Add("X-Ratelimit-Used", "5");
            
            // Act
            var result = await InvokeProcessResponse(response);
            
            // Assert
            Assert.True(result.Error);
            Assert.Equal("Test error message", result.Message);
            Assert.Equal("char-location", result.RateLimitGroup);
            Assert.Equal("150/15m", result.RateLimitLimit);
            Assert.Equal(50, result.RateLimitRemaining);
            Assert.Equal(5, result.RateLimitUsed);
            Assert.Equal(0, result.RetryAfter); // No Retry-After header in non-429 responses
        }

        [Fact]
        public async Task ProcessResponse_429WithMissingHeaders_ShouldNotThrowException()
        {
            // Arrange - Create a 429 response without rate limit headers
            var response = new HttpResponseMessage((HttpStatusCode)429)
            {
                Content = new StringContent("")
            };
            
            // Act & Assert - should not throw an exception
            var result = await InvokeProcessResponse(response);
            
            Assert.True(result.Error);
            Assert.Contains("Rate limit exceeded", result.Message);
            Assert.Null(result.RateLimitGroup);
            Assert.Equal(0, result.RateLimitRemaining);
        }

        [Fact]
        public async Task ProcessResponse_429WithRateLimitHeaders_ShouldParseCorrectly()
        {
            // Arrange - Create a 429 response with rate limit headers
            var response = new HttpResponseMessage((HttpStatusCode)429)
            {
                Content = new StringContent("")
            };
            response.Headers.Add("X-Ratelimit-Group", "global");
            response.Headers.Add("X-Ratelimit-Limit", "150/15m");
            response.Headers.Add("X-Ratelimit-Remaining", "0");
            response.Headers.Add("X-Ratelimit-Used", "5");
            response.Headers.Add("Retry-After", "120");
            
            // Act
            var result = await InvokeProcessResponse(response);
            
            // Assert
            Assert.True(result.Error);
            Assert.Contains("Rate limit exceeded", result.Message);
            Assert.Equal("global", result.RateLimitGroup);
            Assert.Equal("150/15m", result.RateLimitLimit);
            Assert.Equal(0, result.RateLimitRemaining);
            Assert.Equal(5, result.RateLimitUsed);
            Assert.Equal(120, result.RetryAfter); // Retry-After is present in 429 responses
        }

        [Fact]
        public async Task ProcessResponse_520WithMissingHeaders_ShouldNotThrowException()
        {
            // Arrange - Create a 520 response without rate limit headers
            var response = new HttpResponseMessage((HttpStatusCode)520)
            {
                Content = new StringContent("")
            };
            
            // Act & Assert - should not throw an exception
            var result = await InvokeProcessResponse(response);
            
            Assert.True(result.Error);
            Assert.Contains("Internal error thrown by EVE server", result.Message);
            Assert.Null(result.RateLimitGroup);
            Assert.Equal(0, result.RateLimitRemaining);
        }

        [Fact]
        public async Task ProcessResponse_422WithMissingHeaders_ShouldNotThrowException()
        {
            // Arrange - Create a 422 response without rate limit headers
            var response = new HttpResponseMessage((HttpStatusCode)422)
            {
                Content = new StringContent("Invalid request")
            };
            
            // Act & Assert - should not throw an exception
            var result = await InvokeProcessResponse(response);
            
            Assert.True(result.Error);
            Assert.Contains("Your request was invalid", result.Message);
            Assert.Null(result.RateLimitGroup);
            Assert.Equal(0, result.RateLimitRemaining);
        }

        [Fact]
        public async Task ProcessResponse_DefaultCaseWithMissingHeaders_ShouldNotThrowException()
        {
            // Arrange - Create a response with an unhandled status code and no headers
            var response = new HttpResponseMessage((HttpStatusCode)418) // I'm a teapot
            {
                Content = new StringContent("")
            };
            
            // Act & Assert - should not throw an exception
            var result = await InvokeProcessResponse(response);
            
            Assert.True(result.Error);
            Assert.Contains("An error code we didn't handle was returned", result.Message);
            Assert.Null(result.RateLimitGroup);
            Assert.Equal(0, result.RateLimitRemaining);
        }

        [Fact]
        public async Task ProcessResponse_SuccessWithMissingWarningHeader_ShouldNotThrowException()
        {
            // Arrange - Create a successful response without warning header
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}")
            };
            
            // Act & Assert - should not throw an exception
            var result = await InvokeProcessResponse(response);
            
            Assert.False(result.Error);
            Assert.False(result.LegacyWarning);
        }

        [Fact]
        public async Task ProcessResponse_SuccessWithWarningHeader_ShouldParseCorrectly()
        {
            // Arrange - Create a successful response with warning header
            // RFC 7234 warning header format: warn-code SP warn-agent SP warn-text
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}")
            };
            // Use a properly formatted warning header per RFC 7234
            response.Headers.TryAddWithoutValidation("warning", "299 - \"This endpoint is deprecated\"");
            
            // Act
            var result = await InvokeProcessResponse(response);
            
            // Assert
            Assert.False(result.Error);
            Assert.True(result.LegacyWarning);
            Assert.Contains("299", result.Message);
        }

        [Fact]
        public async Task ProcessResponse_WithRateLimitingHeaders_ShouldParseAllHeaders()
        {
            // Arrange - Create a successful response with all rate limiting headers
            using (var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}")
            })
            {
                response.Headers.Add("X-Ratelimit-Group", "universe-types");
                response.Headers.Add("X-Ratelimit-Limit", "150/15m");
                response.Headers.Add("X-Ratelimit-Remaining", "142");
                response.Headers.Add("X-Ratelimit-Used", "2");
                
                // Act
                var result = await InvokeProcessResponse(response);
                
                // Assert
                Assert.False(result.Error);
                Assert.Equal("universe-types", result.RateLimitGroup);
                Assert.Equal("150/15m", result.RateLimitLimit);
                Assert.Equal(142, result.RateLimitRemaining);
                Assert.Equal(2, result.RateLimitUsed);
                Assert.Equal(0, result.RetryAfter); // No Retry-After in success responses
            }
        }

        [Fact]
        public async Task ProcessResponse_NotModifiedWithRateLimitHeaders_ShouldParseCorrectly()
        {
            // Arrange - Create a 304 Not Modified response with rate limit headers
            using (var response = new HttpResponseMessage(HttpStatusCode.NotModified)
            {
                Content = new StringContent("")
            })
            {
                response.Headers.Add("X-Ratelimit-Group", "market-history");
                response.Headers.Add("X-Ratelimit-Remaining", "145");
                
                // Act
                var result = await InvokeProcessResponse(response);
                
                // Assert
                Assert.False(result.Error);
                Assert.True(result.NotModified);
                Assert.Equal("market-history", result.RateLimitGroup);
                Assert.Equal(145, result.RateLimitRemaining);
            }
        }

        [Fact]
        public async Task ProcessResponse_WithCursorPagination_ShouldParseCursorInfo()
        {
            // Arrange - Create a successful response with cursor-based pagination
            var jsonResponse = @"{
                ""cursor"": {
                    ""before"": ""token_before_123"",
                    ""after"": ""token_after_456""
                }
            }";
            
            using (var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(jsonResponse)
            })
            {
                // Act
                var result = await InvokeProcessResponse(response);
                
                // Assert
                Assert.False(result.Error);
                Assert.NotNull(result.Cursor);
                Assert.Equal("token_before_123", result.Cursor.Before);
                Assert.Equal("token_after_456", result.Cursor.After);
            }
        }

        [Fact]
        public async Task ProcessResponse_WithoutCursorPagination_ShouldHaveNullCursor()
        {
            // Arrange - Create a successful response without cursor information
            var jsonResponse = @"{
                ""data"": [1, 2, 3]
            }";
            
            using (var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(jsonResponse)
            })
            {
                // Act
                var result = await InvokeProcessResponse(response);
                
                // Assert
                Assert.False(result.Error);
                Assert.Null(result.Cursor);
            }
        }

        [Fact]
        public async Task ProcessResponse_WithPartialCursorInfo_ShouldParseAvailableTokens()
        {
            // Arrange - Create a response with only "after" cursor token
            var jsonResponse = @"{
                ""cursor"": {
                    ""after"": ""token_after_only""
                }
            }";
            
            using (var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(jsonResponse)
            })
            {
                // Act
                var result = await InvokeProcessResponse(response);
                
                // Assert
                Assert.False(result.Error);
                Assert.NotNull(result.Cursor);
                Assert.Null(result.Cursor.Before);
                Assert.Equal("token_after_only", result.Cursor.After);
            }
        }

        [Fact]
        public async Task ProcessResponse_SuccessWithCacheControlMaxAge_ShouldParseCorrectly()
        {
            // Arrange - Create a successful response with a Cache-Control max-age header.
            // ESI deprecated Expires in favor of Cache-Control for event-driven cache invalidation.
            using (var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}")
            })
            {
                response.Headers.CacheControl = new CacheControlHeaderValue
                {
                    MaxAge = TimeSpan.FromSeconds(120)
                };

                // Act
                var result = await InvokeProcessResponse(response);

                // Assert
                Assert.False(result.Error);
                Assert.Equal(TimeSpan.FromSeconds(120), result.CacheControlMaxAge);
            }
        }

        [Fact]
        public async Task ProcessResponse_SuccessWithoutCacheControl_ShouldHaveNullMaxAge()
        {
            // Arrange - Create a successful response without a Cache-Control header
            using (var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}")
            })
            {
                // Act
                var result = await InvokeProcessResponse(response);

                // Assert
                Assert.False(result.Error);
                Assert.Null(result.CacheControlMaxAge);
            }
        }

        [Fact]
        public async Task ProcessResponse_NotModifiedWithCacheControlMaxAge_ShouldParseCorrectly()
        {
            // Arrange - Cache-Control should also be captured on 304 Not Modified responses
            using (var response = new HttpResponseMessage(HttpStatusCode.NotModified)
            {
                Content = new StringContent("")
            })
            {
                response.Headers.CacheControl = new CacheControlHeaderValue
                {
                    MaxAge = TimeSpan.FromSeconds(300)
                };

                // Act
                var result = await InvokeProcessResponse(response);

                // Assert
                Assert.False(result.Error);
                Assert.True(result.NotModified);
                Assert.Equal(TimeSpan.FromSeconds(300), result.CacheControlMaxAge);
            }
        }

        [Fact]
        public void ExtractJsonProperty_NumericAndArrayValues_ReplacesJsonString()
        {
            var method = typeof(APIBase).GetMethod("ExtractJsonProperty",
                BindingFlags.NonPublic | BindingFlags.Static);
            Assert.NotNull(method);

            var wingResponse = new APIResponse { JSONString = @"{""wing_id"": 123456789}" };
            method.Invoke(null, new object[] { wingResponse, "wing_id" });
            Assert.Equal("123456789", wingResponse.JSONString);

            var routeResponse = new APIResponse { JSONString = @"{""route"": [30000142, 30000144]}" };
            method.Invoke(null, new object[] { routeResponse, "route" });
            Assert.Equal("[30000142, 30000144]", routeResponse.JSONString);
        }

        // Helper method to invoke the private ProcessResponse method using reflection
        private async Task<APIResponse> InvokeProcessResponse(HttpResponseMessage response)
        {
            var method = typeof(APIBase).GetMethod("ProcessResponse", 
                BindingFlags.NonPublic | BindingFlags.Static);
            
            if (method == null)
            {
                throw new InvalidOperationException("ProcessResponse method not found");
            }
            
            var task = (Task<APIResponse>)method.Invoke(null, new object[] { response });
            return await task;
        }
    }
}
