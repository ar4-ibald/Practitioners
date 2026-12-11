
using Practitioners.Api.Models;

namespace Practitioners.Api.Dtos;

public static class FhirPractitionerMapper
{
    public static object ToFhir(Practitioner p) => new
    {
        resourceType = "Practitioner",
        id = p.Id.ToString(),
        meta = new
        {
            versionId = p.Version.ToString(),
            lastUpdated = p.UpdatedAt.ToString("O")
        },
        active = p.IsActive,
        name = new[] {
            new {
                use = "official",
                family = p.LastName,
                given  = new[] { p.FirstName }
            }
        },
        telecom = BuildTelecom(p),
        qualification = p.Speciality is null ? Array.Empty<object>() : new object[] {
            new { code = new { text = p.Speciality } }
        },
        extension = p.PlaceOfWork is null ? null : new[] {
            new {
                url = "http://example.org/fhir/StructureDefinition/placeOfWork",
                valueString = p.PlaceOfWork
            }
        }
    };

    private static object[] BuildTelecom(Practitioner p)
    {
        var list = new List<object>();
        if (!string.IsNullOrWhiteSpace(p.Phone))
            list.Add(new { system = "phone", value = p.Phone, use = "work" });
        if (!string.IsNullOrWhiteSpace(p.Email))
            list.Add(new { system = "email", value = p.Email, use = "work" });
        return list.ToArray();
    }

    public static object ToFhirBundle(IReadOnlyList<Practitioner> items, int total, int offset, int count)
    {
        var entries = items.Select((p, idx) => new {
            fullUrl = $"/api/practitioners/{p.Id}",
            resource = ToFhir(p),
            search = new { mode = "match" }
        });
        return new
        {
            resourceType = "Bundle",
            type = "searchset",
            total,
            link = new[] {
                new { relation = "self", url = $"?_count={count}&_offset={offset}" }
            },
            entry = entries
        };
    }
}