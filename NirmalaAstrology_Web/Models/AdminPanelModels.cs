using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace NirmalaAstrology_Web.Models
{
    public sealed class RemedyModel
    {
        public int RemedyId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(150)]
        public string PlanetOrProblem { get; set; }

        [Required]
        public string Description { get; set; }

        public string ProcedureText { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public sealed class AdminMantraRow
    {
        public int MantraId { get; set; }
        public string DayName { get; set; }
        public string Deity { get; set; }
        public string Title { get; set; }
        public string Sanskrit { get; set; }
        public string Transliteration { get; set; }
        public string Meaning { get; set; }
        public string Benefit { get; set; }
        public int ChantCount { get; set; }
        public string AudioUrl { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed class ChartSummaryModel
    {
        public int SummaryId { get; set; }
        public int? ClientUserId { get; set; }

        [Required]
        [StringLength(150)]
        public string ClientName { get; set; }

        [Required]
        public DateTime BirthDate { get; set; }

        public TimeSpan? BirthTime { get; set; }
        public string PlaceText { get; set; }
        public string LagnaText { get; set; }
        public string MoonText { get; set; }
        public string SunText { get; set; }
        public string HighlightsJson { get; set; }
        public bool IsActive { get; set; }
    }

    public sealed class BulkUploadResult
    {
        public int BatchId { get; set; }
        public string MasterType { get; set; }
        public int RowsTotal { get; set; }
        public int Inserted { get; set; }
        public int Updated { get; set; }
        public int Skipped { get; set; }
        public int Failed { get; set; }
        public List<BulkUploadError> Errors { get; set; }

        public BulkUploadResult()
        {
            Errors = new List<BulkUploadError>();
        }
    }

    public sealed class BulkUploadError
    {
        public int RowNumber { get; set; }
        public string Reason { get; set; }
        public string RawRowJson { get; set; }
    }

    public sealed class AdminUploadBatchRow
    {
        public int BatchId { get; set; }
        public string MasterType { get; set; }
        public string FileName { get; set; }
        public DateTime UploadedAt { get; set; }
        public int RowsTotal { get; set; }
        public int RowsInserted { get; set; }
        public int RowsUpdated { get; set; }
        public int RowsSkipped { get; set; }
        public int RowsFailed { get; set; }
        public string Status { get; set; }
    }

    public sealed class DesktopValidateRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string LicenceKey { get; set; }
        public string DeviceId { get; set; }
    }

    public sealed class PagedResult<T>
    {
        public IList<T> Items { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }

        public PagedResult()
        {
            Items = new List<T>();
        }
    }
}
