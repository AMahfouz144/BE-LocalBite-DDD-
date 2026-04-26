using Application.Common.Results;
using Application.Features.Menus.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Menus.Queries
{
	public record GetMenuQuery(): IRequest<Result<List<MenuDto>>>;
}
