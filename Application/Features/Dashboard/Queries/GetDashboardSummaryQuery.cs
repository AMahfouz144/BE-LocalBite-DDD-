using Application.Common.Results;
using Application.Features.Dashboard.DTOs;
using MediatR;


namespace Application.Features.Dashboard
{
	public record GetDashboardSummaryQuery(): IRequest<Result<DashboardSummaryDto>>;
}
