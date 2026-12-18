using CK.Auth;
using CK.Cris;

namespace CK.IO.UserInvitation;

[Internal]
public partial interface ISetUserInvitationIsActiveCommand : ICommand<ISetUserInvitationIsActiveCommandResult>, ICommandAuthNormal
{
    int InvitationId { get; set; }

    bool IsActive { get; set; }
}

public partial interface ISetUserInvitationIsActiveCommandResult : IStandardResultPart { }
