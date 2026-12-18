using CK.Auth;
using CK.Cris;

namespace CK.IO.UserInvitation;

[Internal]
public partial interface IDestroyUserInvitationCommand : ICommand<IDestroyUserInvitationCommandResult>, ICommandAuthNormal
{
    int InvitationId { get; set; }
}

public partial interface IDestroyUserInvitationCommandResult : IStandardResultPart { }
