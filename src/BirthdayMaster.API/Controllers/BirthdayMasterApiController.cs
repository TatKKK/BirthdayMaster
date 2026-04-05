using BirthdayMaster.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace BirthdayMaster.API.Controllers;

/// <summary>
/// Base for resource endpoints; documents standard error shape for OpenAPI / Angular clients.
/// </summary>
[ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
public abstract class BirthdayMasterApiController : ApiControllerBase
{
}
