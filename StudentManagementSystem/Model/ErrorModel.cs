using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StudentManagementSystem.Model
{
 public class ErrorModel
 {
 public string? RequestId { get; set; }
 public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
 }
}
