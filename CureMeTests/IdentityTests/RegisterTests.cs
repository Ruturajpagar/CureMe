using CureMe.Areas.Identity.Pages.Account;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Framework;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CureMeTests.IdentityTests
{
    public class RegisterTests
    {
        private readonly RegisterModel _registerModel;
        private readonly Mock<UserManager<IdentityUser>> _mockUserManager;
        private readonly Mock<IUserStore<IdentityUser>> _mockUserStore;
        private readonly Mock<IOptions<IdentityUser>> _mockUserStoreOptions;
        private readonly Mock<ILogger<RegisterModel>> _mockLogger;
        private readonly Mock<SignInManager<IdentityUser>> _mockSignInManager;
        private readonly Mock<IEmailSender> _mockEmailSender;
        private readonly Mock<IUrlHelper> _mockUrlHelper;

        public RegisterTests()
        {
            _mockUserStore = new Mock<IUserStore<IdentityUser>>();
            _mockUserStoreOptions = new Mock<IOptions<IdentityUser>>();
            _mockLogger = new Mock<ILogger<RegisterModel>>();

            _mockUserManager = new Mock<UserManager<IdentityUser>>
                (
                    _mockUserStore.Object,
                    _mockUserStoreOptions,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    _mockLogger.Object
                );

            _mockSignInManager = new Mock<SignInManager<IdentityUser>>
                (
                    _mockUserManager.Object,
                    new Mock<IHttpContextAccessor>(),
                    new Mock<IUserClaimsPrincipalFactory<IdentityUser>>(),
                    _mockUserStoreOptions.Object,
                    _mockLogger.Object,
                    null,
                    null
                );

            _mockEmailSender = new Mock<IEmailSender> ();

            _mockUrlHelper = new Mock<IUrlHelper>();
            _mockUrlHelper.Setup(s => s.Content(It.IsAny<string>())).Returns((string url) => url);

            _registerModel = new RegisterModel(_mockUserManager.Object, _mockUserStore.Object, _mockSignInManager.Object, _mockLogger.Object, _mockEmailSender.Object)
            {
                Url = _mockUrlHelper.Object,
            };
            
        }
    }
}
