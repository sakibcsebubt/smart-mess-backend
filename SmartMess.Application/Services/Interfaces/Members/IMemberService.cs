namespace SmartMess.Application.Services.Interfaces.Members;

public interface IMemberService
{
    Task<List<MemberDto>> ListAsync();
    Task<MemberDto> GetAsync(int id);
    Task<MemberDto> CreateAsync(CreateMemberRequest request);
    Task<MemberDto> UpdateAsync(int id, UpdateMemberRequest request);
    Task<MemberDto> DeactivateAsync(int id, DeactivateMemberRequest request);
    Task<MemberDto> ActivateAsync(int id);
    Task ResetPasswordAsync(int id, ResetPasswordRequest request);
}
