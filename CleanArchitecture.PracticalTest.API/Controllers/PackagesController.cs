using System;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using CleanArchitecture.PracticalTest.Application.DTO.Common;
using CleanArchitecture.PracticalTest.Application.Features.Packages.Commands.CreatePackage;
using CleanArchitecture.PracticalTest.Application.Features.Packages.Commands.UpdatePackageStatus;
using CleanArchitecture.PracticalTest.Application.Features.Packages.Commands.AssignRoute;
using CleanArchitecture.PracticalTest.Application.Features.Packages.Queries.GetPackageById;
using CleanArchitecture.PracticalTest.Application.DTO.Packages;

namespace CleanArchitecture.PracticalTest.API.Controllers
{
    [ApiController]
    [Route("api/v1/packages")]
    public class PackagesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IStringLocalizer<PackagesController> _localizer;

        public PackagesController(
            IMediator mediator,
            IStringLocalizer<PackagesController> localizer)
        {
            _mediator = mediator;
            _localizer = localizer;
        }

        // ------------------------------------------------------------
        // 1) POST /api/v1/packages  -> Registrar paquete
        // ------------------------------------------------------------
        [HttpPost]
        public async Task<ActionResult<APIResponse<Guid>>> CreatePackage(
            [FromBody] CreatePackageCommand command)
        {
            var result = await _mediator.Send(command);
            var message = _localizer.GetString("Entity.Created");

            return Ok(APIResponse.From(result, message));
        }

        // ------------------------------------------------------------
        // 2) PATCH /api/v1/packages/{id}/status  -> Cambiar estado
        // ------------------------------------------------------------
        [HttpPatch("{id:guid}/status")]
        public async Task<ActionResult<APIResponse<Guid>>> UpdateStatus(
            Guid id,
            [FromBody] UpdatePackageStatusCommand command)
        {
            command.PackageId = id;

            var result = await _mediator.Send(command);
            var message = _localizer.GetString("Entity.Updated");

            return Ok(APIResponse.From(result, message));
        }

        // ------------------------------------------------------------
        // 3) GET /api/v1/packages/{id} -> Obtener paquete + historial
        // ------------------------------------------------------------
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<APIResponse<PackageDto>>> GetById(Guid id)
        {
            var query = new GetPackageByIdQuery { Id = id };

            var result = await _mediator.Send(query);
            var message = _localizer.GetString("Entity.Found");

            return Ok(APIResponse.From(result, message));
        }

        // ------------------------------------------------------------
        // 4) POST /api/v1/packages/{id}/assign-route
        // ------------------------------------------------------------
        [HttpPost("{id:guid}/assign-route")]
        public async Task<ActionResult<APIResponse<Guid>>> AssignRoute(
            Guid id,
            [FromBody] AssignRouteCommand command)
        {
            command.PackageId = id;

            var result = await _mediator.Send(command);
            var message = _localizer.GetString("Entity.Updated");

            return Ok(APIResponse.From(result, message));
        }
    }
}

