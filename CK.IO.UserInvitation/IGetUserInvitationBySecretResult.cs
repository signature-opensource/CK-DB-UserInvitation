using CK.Cris;

namespace CK.IO.UserInvitation;

public partial interface IGetUserInvitationBySecretResult : IStandardResultPart
{
    IPartialUserInvitation? Invitation { get; set; }
}
