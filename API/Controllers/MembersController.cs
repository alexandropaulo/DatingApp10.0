using API.Data;
using API.Entities;
using API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore; //Alterado para usar o repositório IMembers

namespace API.Controllers;
/* Retirado deviddo a alteração para herdar da classe base
[Route("api/[controller]")] //localhost:5001/members
[ApiController]*/

 //ControllerBase Alterado para herdar da classe modelo
//public class MembersController(AppDbContext context) : BaseApiController

//Alterado para usar o repositório IMembers
public class MembersController(IMemberRepository memberRepository) : BaseApiController 
{
    [Authorize]    
    [HttpGet]
    //Alterado para usar o repositório IMembers
    //public async Task<ActionResult<IReadOnlyList<AppUser>>> GetMembers()
    public async Task<ActionResult<IReadOnlyList<Member>>> GetMembers()
    {
        //Alterado para usar o repositório IMembers
        //var members = await context.Users.ToListAsync();
        //return members;

        return Ok (await memberRepository.GetMembersAsync());
    }


    [HttpGet("{id}")] //localhost:5001/members/bop=id
    //Alterado para usar o repositório IMembers
    //public async Task<ActionResult<AppUser>> GetMember(string id)
    public async Task<ActionResult<Member>> GetMember(string id)
    {
        //Alterado para usar o repositório IMembers
        //var member = await context.Users.FindAsync(id);
        var member = await memberRepository.GetMemberByIdAsync(id);     
        if (member == null) return NotFound();
        return member;
        

    }

    [HttpGet("{id}/photos")]
    public async Task<ActionResult<IReadOnlyList<Photo>>> GetMemberPhotos(string id)
    {
        return Ok (await memberRepository.GetPhotosForMemberAsync(id));
    }
}
