using CK.Auth;
using CK.Cris;
using System;

namespace CK.IO.UserInvitation;

[Internal]
public partial interface ISetUserInvitationExpirationDateCommand : ICommand<ISetUserInvitationExpirationDateCommandResult>, ICommandAuthNormal
{
    int InvitationId { get; set; }

    DateTime NewExpirationDate { get; set; }
}

public partial interface ISetUserInvitationExpirationDateCommandResult : IStandardResultPart { }
