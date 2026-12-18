using CK.Auth;
using CK.Cris;
using System.Collections.Generic;

namespace CK.IO.UserInvitation;

[Internal]
public partial interface IGetUserInvitationsQCommand : ICommand<IList<IUserInvitation>>, ICommandAuthNormal
{
}
