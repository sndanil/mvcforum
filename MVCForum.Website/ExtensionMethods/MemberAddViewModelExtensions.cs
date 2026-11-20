namespace MvcForum.Web.ViewModels.ExtensionMethods
{
    using Core.Constants;
    using Core.ExtensionMethods;
    using Core.Models.Entities;
    using Member;

    public static partial class MemberAddViewModelExtensions
    {
        /// <summary>
        /// Converts a add view model to a membershipuser
        /// </summary>
        /// <param name="viewModel"></param>
        /// <returns></returns>
        public static MembershipUser ToMembershipUser(this MemberAddViewModel viewModel)
        {
            var userToSave = new MembershipUser
            {
                UserName = viewModel.UserName,
                Email = viewModel.Email,
                Password = viewModel.Password,
                IsApproved = viewModel.IsApproved,
                Comment = viewModel.Comment
            };

            // Save the return url on the user to
            if (!string.IsNullOrWhiteSpace(viewModel.ReturnUrl))
            {
                userToSave.SetExtendedDataValue(Constants.ExtendedDataKeys.ReturnUrl, viewModel.ReturnUrl);
            }

            return userToSave;
        }
    }
}