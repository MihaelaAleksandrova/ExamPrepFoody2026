using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Foody_ExamPrep2026.DTOs
{
    internal class AuthenticationDTO
    {
        [JsonPropertyName("accessToken")]
        public string? AccessToken { get; set; }
    }
}
