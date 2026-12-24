using Core.Entities.Concrete;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Collections.Generic;

namespace DataAccess.Concrete.Configurations
{
    public class TranslateEntityConfiguration : BaseConfiguration<Translate>
    {
        public override void Configure(EntityTypeBuilder<Translate> builder)
        {
            builder.Property(x => x.LangId).IsRequired();
            builder.Property(x => x.Code).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Value).HasMaxLength(500).IsRequired();
            builder.HasData(GetTranslates());

            base.Configure(builder);
        }

        private List<Translate> GetTranslates()
        {
            var translates = new List<Translate>()
            {
               new Translate { Id = 1, LangId = 1, Code = "Login", Value = "Giriş" },
                new Translate { Id = 2, LangId = 1, Code = "Email", Value = "E posta" },
                new Translate { Id = 3, LangId = 1, Code = "Password", Value = "Parola" },
                new Translate { Id = 4, LangId = 1, Code = "Update", Value = "Güncelle" },
                new Translate { Id = 5, LangId = 1, Code = "Delete", Value = "Sil" },
                new Translate { Id = 6, LangId = 1, Code = "UsersGroups", Value = "Kullanıcının Grupları" },
                new Translate { Id = 7, LangId = 1, Code = "UsersClaims", Value = "Kullanıcının Yetkileri" },
                new Translate { Id = 8, LangId = 1, Code = "Create", Value = "Yeni" },
                new Translate { Id = 9, LangId = 1, Code = "Users", Value = "Kullanıcılar" },
                new Translate { Id = 10, LangId = 1, Code = "Groups", Value = "Gruplar" },
                new Translate { Id = 11, LangId = 2, Code = "Login", Value = "Login" },
                new Translate { Id = 12, LangId = 2, Code = "Email", Value = "Email" },
                new Translate { Id = 13, LangId = 2, Code = "Password", Value = "Password" },
                new Translate { Id = 14, LangId = 2, Code = "Update", Value = "Update" },
                new Translate { Id = 15, LangId = 2, Code = "Delete", Value = "Delete" },
                new Translate { Id = 16, LangId = 2, Code = "UsersGroups", Value = "User's Groups" },
                new Translate { Id = 17, LangId = 2, Code = "UsersClaims", Value = "User's Claims" },
                new Translate { Id = 18, LangId = 2, Code = "Create", Value = "Create" },
                new Translate { Id = 19, LangId = 2, Code = "Users", Value = "Users" },
                new Translate { Id = 20, LangId = 2, Code = "Groups", Value = "Groups" },
                new Translate { Id = 21, LangId = 1, Code = "OperationClaim", Value = "Operasyon Yetkileri" },
                new Translate { Id = 22, LangId = 2, Code = "OperationClaim", Value = "Operation Claim" },
                new Translate { Id = 23, LangId = 1, Code = "Languages", Value = "Diller" },
                new Translate { Id = 24, LangId = 2, Code = "Languages", Value = "Languages" },
                new Translate { Id = 25, LangId = 1, Code = "TranslateWords", Value = "Dil Çevirileri" },
                new Translate { Id = 26, LangId = 2, Code = "TranslateWords", Value = "Translate Words" },
                new Translate { Id = 27, LangId = 1, Code = "Management", Value = "Yönetim" },
                new Translate { Id = 28, LangId = 2, Code = "Management", Value = "Management" },
                new Translate { Id = 29, LangId = 1, Code = "AppMenu", Value = "Uygulama" },
                new Translate { Id = 30, LangId = 2, Code = "AppMenu", Value = "Application" },
                new Translate { Id = 31, LangId = 1, Code = "Added", Value = "Başarıyla Eklendi." },
                new Translate { Id = 32, LangId = 2, Code = "Added", Value = "Successfully Added." },
                new Translate { Id = 33, LangId = 1, Code = "Updated", Value = "Başarıyla Güncellendi." },
                new Translate { Id = 34, LangId = 2, Code = "Updated", Value = "Successfully Updated." },
                new Translate { Id = 35, LangId = 1, Code = "Deleted", Value = "Başarıyla Silindi." },
                new Translate { Id = 36, LangId = 2, Code = "Deleted", Value = "Successfully Deleted." },
                new Translate
                { Id = 37, LangId = 1, Code = "OperationClaimExists", Value = "Bu operasyon izni zaten mevcut." },
                new Translate
                {
                    Id = 38,
                    LangId = 2,
                    Code = "OperationClaimExists",
                    Value = "This operation permit already exists."
                },
                new Translate
                {
                    Id = 39,
                    LangId = 1,
                    Code = "StringLengthMustBeGreaterThanThree",
                    Value = "Lütfen En Az 3 Karakterden Oluşan Bir İfade Girin."
                },
                new Translate
                {
                    Id = 40,
                    LangId = 2,
                    Code = "StringLengthMustBeGreaterThanThree",
                    Value = "Please Enter A Phrase Of At Least 3 Characters."
                },
                new Translate { Id = 41, LangId = 1, Code = "CouldNotBeVerifyCid", Value = "Kimlik No Doğrulanamadı." },
                new Translate
                { Id = 42, LangId = 2, Code = "CouldNotBeVerifyCid", Value = "Could not be verify Citizen Id" },
                new Translate { Id = 43, LangId = 1, Code = "VerifyCid", Value = "Kimlik No Doğrulandı." },
                new Translate { Id = 44, LangId = 2, Code = "VerifyCid", Value = "Verify Citizen Id" },
                new Translate
                {
                    Id = 45,
                    LangId = 1,
                    Code = "AuthorizationsDenied",
                    Value = "Yetkiniz olmayan bir alana girmeye çalıştığınız tespit edildi."
                },
                new Translate
                {
                    Id = 46,
                    LangId = 2,
                    Code = "AuthorizationsDenied",
                    Value =
                        "It has been detected that you are trying to enter an area that you do not have authorization."
                },
                new Translate
                {
                    Id = 47,
                    LangId = 1,
                    Code = "UserNotFound",
                    Value = "Kimlik Bilgileri Doğrulanamadı. Lütfen Yeni Kayıt Ekranını kullanın."
                },
                new Translate
                {
                    Id = 48,
                    LangId = 2,
                    Code = "UserNotFound",
                    Value = "Credentials Could Not Verify. Please use the New Registration Screen."
                },
                new Translate
                {
                    Id = 49,
                    LangId = 1,
                    Code = "PasswordError",
                    Value = "Kimlik Bilgileri Doğrulanamadı, Kullanıcı adı ve/veya parola hatalı."
                },
                new Translate
                {
                    Id = 50,
                    LangId = 2,
                    Code = "PasswordError",
                    Value = "Credentials Failed to Authenticate, Username and / or password incorrect."
                },
                new Translate { Id = 51, LangId = 1, Code = "SuccessfulLogin", Value = "Sisteme giriş başarılı." },
                new Translate
                { Id = 52, LangId = 2, Code = "SuccessfulLogin", Value = "Login to the system is successful." },
                new Translate
                {
                    Id = 53,
                    LangId = 1,
                    Code = "SendMobileCode",
                    Value = "Lütfen Size SMS Olarak Gönderilen Kodu Girin!"
                },
                new Translate
                {
                    Id = 54,
                    LangId = 2,
                    Code = "SendMobileCode",
                    Value = "Please Enter The Code Sent To You By SMS!"
                },
                new Translate
                {
                    Id = 55,
                    LangId = 1,
                    Code = "NameAlreadyExist",
                    Value = "Oluşturmaya Çalıştığınız Nesne Zaten Var."
                },
                new Translate
                {
                    Id = 56,
                    LangId = 2,
                    Code = "NameAlreadyExist",
                    Value = "The Object You Are Trying To Create Already Exists."
                },
                new Translate
                {
                    Id = 57,
                    LangId = 1,
                    Code = "WrongCID",
                    Value = "Vatandaşlık No Sistemimizde Bulunamadı. Lütfen Yeni Kayıt Oluşturun!"
                },
                new Translate
                {
                    Id = 58,
                    LangId = 2,
                    Code = "WrongCID",
                    Value = "Citizenship Number Not Found In Our System. Please Create New Registration!"
                },
                new Translate { Id = 59, LangId = 1, Code = "CID", Value = "Vatandaşlık No" },
                new Translate { Id = 60, LangId = 2, Code = "CID", Value = "Citizenship Number" },
                new Translate { Id = 61, LangId = 1, Code = "PasswordEmpty", Value = "Parola boş olamaz!" },
                new Translate { Id = 62, LangId = 2, Code = "PasswordEmpty", Value = "Password can not be empty!" },
                new Translate
                {
                    Id = 63,
                    LangId = 1,
                    Code = "PasswordLength",
                    Value = "Minimum 8 Karakter Uzunluğunda Olmalıdır!"
                },
                new Translate
                { Id = 64, LangId = 2, Code = "PasswordLength", Value = "Must be at least 8 characters long! " },
                new Translate
                {
                    Id = 65,
                    LangId = 1,
                    Code = "PasswordUppercaseLetter",
                    Value = "En Az 1 Büyük Harf İçermelidir!"
                },
                new Translate
                {
                    Id = 66,
                    LangId = 2,
                    Code = "PasswordUppercaseLetter",
                    Value = "Must Contain At Least 1 Capital Letter!"
                },
                new Translate
                {
                    Id = 67,
                    LangId = 1,
                    Code = "PasswordLowercaseLetter",
                    Value = "En Az 1 Küçük Harf İçermelidir!"
                },
                new Translate
                {
                    Id = 68,
                    LangId = 2,
                    Code = "PasswordLowercaseLetter",
                    Value = "Must Contain At Least 1 Lowercase Letter!"
                },
                new Translate { Id = 69, LangId = 1, Code = "PasswordDigit", Value = "En Az 1 Rakam İçermelidir!" },
                new Translate
                { Id = 70, LangId = 2, Code = "PasswordDigit", Value = "It Must Contain At Least 1 Digit!" },
                new Translate
                { Id = 71, LangId = 1, Code = "PasswordSpecialCharacter", Value = "En Az 1 Simge İçermelidir!" },
                new Translate
                {
                    Id = 72,
                    LangId = 2,
                    Code = "PasswordSpecialCharacter",
                    Value = "Must Contain At Least 1 Symbol!"
                },
                new Translate
                {
                    Id = 73,
                    LangId = 1,
                    Code = "SendPassword",
                    Value = "Yeni Parolanız E-Posta Adresinize Gönderildi."
                },
                new Translate
                {
                    Id = 74,
                    LangId = 2,
                    Code = "SendPassword",
                    Value = "Your new password has been sent to your e-mail address."
                },
                new Translate { Id = 75, LangId = 1, Code = "InvalidCode", Value = "Geçersiz Bir Kod Girdiniz!" },
                new Translate { Id = 76, LangId = 2, Code = "InvalidCode", Value = "You Entered An Invalid Code!" },
                new Translate
                { Id = 77, LangId = 1, Code = "SmsServiceNotFound", Value = "SMS Servisine Ulaşılamıyor." },
                new Translate
                { Id = 78, LangId = 2, Code = "SmsServiceNotFound", Value = "Unable to Reach SMS Service." },
                new Translate
                {
                    Id = 79,
                    LangId = 1,
                    Code = "TrueButCellPhone",
                    Value = "Bilgiler doğru. Cep telefonu gerekiyor."
                },
                new Translate
                {
                    Id = 80,
                    LangId = 2,
                    Code = "TrueButCellPhone",
                    Value = "The information is correct. Cell phone is required."
                },
                new Translate
                { Id = 81, LangId = 1, Code = "TokenProviderException", Value = "Token Provider boş olamaz!" },
                new Translate
                { Id = 82, LangId = 2, Code = "TokenProviderException", Value = "Token Provider cannot be empty!" },
                new Translate { Id = 83, LangId = 1, Code = "Unknown", Value = "Bilinmiyor!" },
                new Translate { Id = 84, LangId = 2, Code = "Unknown", Value = "Unknown!" },
                new Translate { Id = 85, LangId = 1, Code = "NewPassword", Value = "Yeni Parola:" },
                new Translate { Id = 86, LangId = 2, Code = "NewPassword", Value = "New Password:" },
                new Translate { Id = 87, LangId = 1, Code = "ChangePassword", Value = "Parola Değiştir" },
                new Translate { Id = 88, LangId = 2, Code = "ChangePassword", Value = "Change Password" },
                new Translate { Id = 89, LangId = 1, Code = "Save", Value = "Kaydet" },
                new Translate { Id = 90, LangId = 2, Code = "Save", Value = "Save" },
                new Translate { Id = 91, LangId = 1, Code = "GroupName", Value = "Grup Adı" },
                new Translate { Id = 92, LangId = 2, Code = "GroupName", Value = "Group Name" },
                new Translate { Id = 93, LangId = 1, Code = "FullName", Value = "Tam Adı" },
                new Translate { Id = 94, LangId = 2, Code = "FullName", Value = "Full Name" },
                new Translate { Id = 95, LangId = 1, Code = "Address", Value = "Adres" },
                new Translate { Id = 96, LangId = 2, Code = "Address", Value = "Address" },
                new Translate { Id = 97, LangId = 1, Code = "Notes", Value = "Notlar" },
                new Translate { Id = 98, LangId = 2, Code = "Notes", Value = "Notes" },
                new Translate { Id = 99, LangId = 1, Code = "ConfirmPassword", Value = "Parolayı Doğrula" },
                new Translate { Id = 100, LangId = 2, Code = "ConfirmPassword", Value = "Confirm Password" },
                new Translate { Id = 101, LangId = 1, Code = "Code", Value = "Kod" },
                new Translate { Id = 102, LangId = 2, Code = "Code", Value = "Code" },
                new Translate { Id = 103, LangId = 1, Code = "Alias", Value = "Görünen Ad" },
                new Translate { Id = 104, LangId = 2, Code = "Alias", Value = "Alias" },
                new Translate { Id = 105, LangId = 1, Code = "Description", Value = "Açıklama" },
                new Translate { Id = 106, LangId = 2, Code = "Description", Value = "Description" },
                new Translate { Id = 107, LangId = 1, Code = "Value", Value = "Değer" },
                new Translate { Id = 108, LangId = 2, Code = "Value", Value = "Value" },
                new Translate { Id = 109, LangId = 1, Code = "LangCode", Value = "Dil Kodu" },
                new Translate { Id = 110, LangId = 2, Code = "LangCode", Value = "Lang Code" },
                new Translate { Id = 111, LangId = 1, Code = "Name", Value = "Adı" },
                new Translate { Id = 112, LangId = 2, Code = "Name", Value = "Name" },
                new Translate { Id = 113, LangId = 1, Code = "MobilePhones", Value = "Cep Telefonu" },
                new Translate { Id = 114, LangId = 2, Code = "MobilePhones", Value = "Mobile Phone" },
                new Translate { Id = 115, LangId = 1, Code = "NoRecordsFound", Value = "Kayıt Bulunamadı" },
                new Translate { Id = 116, LangId = 2, Code = "NoRecordsFound", Value = "No Records Found" },
                new Translate { Id = 117, LangId = 1, Code = "Required", Value = "Bu alan zorunludur!" },
                new Translate { Id = 118, LangId = 2, Code = "Required", Value = "This field is required!" },
                new Translate { Id = 119, LangId = 1, Code = "Permissions", Value = "İzinler" },
                new Translate { Id = 120, LangId = 2, Code = "Permissions", Value = "Permissions" },
                new Translate { Id = 121, LangId = 1, Code = "GroupList", Value = "Grup Listesi" },
                new Translate { Id = 122, LangId = 2, Code = "GroupList", Value = "Group List" },
                new Translate { Id = 123, LangId = 1, Code = "GrupPermissions", Value = "Grup Yetkileri" },
                new Translate { Id = 124, LangId = 2, Code = "GrupPermissions", Value = "Group Permissions" },
                new Translate { Id = 125, LangId = 1, Code = "Add", Value = "Ekle" },
                new Translate { Id = 126, LangId = 2, Code = "Add", Value = "Add" },
                new Translate { Id = 127, LangId = 1, Code = "UserList", Value = "Kullanıcı Listesi" },
                new Translate { Id = 128, LangId = 2, Code = "UserList", Value = "User List" },
                new Translate { Id = 129, LangId = 1, Code = "OperationClaimList", Value = "Yetki Listesi" },
                new Translate { Id = 130, LangId = 2, Code = "OperationClaimList", Value = "Operation Claim List" },
                new Translate { Id = 131, LangId = 1, Code = "LanguageList", Value = "Dil Listesi" },
                new Translate { Id = 132, LangId = 2, Code = "LanguageList", Value = "Language List" },
                new Translate { Id = 133, LangId = 1, Code = "TranslateList", Value = "Dil Çeviri Listesi" },
                new Translate { Id = 134, LangId = 2, Code = "TranslateList", Value = "Translate List" },
                new Translate { Id = 135, LangId = 1, Code = "LogList", Value = "İşlem Kütüğü" },
                new Translate { Id = 136, LangId = 2, Code = "LogList", Value = "Log List" },
                new Translate { Id = 137, LangId = 1, Code = "DeleteConfirm", Value = "Emin misiniz?" },
                new Translate { Id = 138, LangId = 2, Code = "DeleteConfirm", Value = "Are you sure?" },
                new Translate { Id = 139, LangId = 1, Code = "Filter", Value = "Filtrele" },
                new Translate { Id = 140, LangId = 2, Code = "Filter", Value = "Filter" },
                new Translate { Id = 141, LangId = 1, Code = "Id", Value = "Id" },
                new Translate { Id = 142, LangId = 2, Code = "Id", Value = "Id" },
                new Translate { Id = 143, LangId = 1, Code = "Ok", Value = "Tamam" },
                new Translate { Id = 144, LangId = 2, Code = "Ok", Value = "OK" },
                new Translate { Id = 145, LangId = 1, Code = "Cancel", Value = "İptal" },
                new Translate { Id = 146, LangId = 2, Code = "Cancel", Value = "Cancel" },
                new Translate { Id = 147, LangId = 1, Code = "SelectAll", Value = "Tümünü Seç" },
                new Translate { Id = 148, LangId = 2, Code = "SelectAll", Value = "Select All" },
                new Translate { Id = 149, LangId = 1, Code = "UnselectAll", Value = "Seçimi Kaldır" },
                new Translate { Id = 150, LangId = 2, Code = "UnselectAll", Value = "Unselect All" },
                new Translate { Id = 151, LangId = 1, Code = "Claims", Value = "Yetkiler" },
                new Translate { Id = 152, LangId = 2, Code = "Claims", Value = "Claims" },
                new Translate { Id = 153, LangId = 1, Code = "Help", Value = "Yardım" },
                new Translate { Id = 154, LangId = 2, Code = "Help", Value = "Help" },
                new Translate { Id = 155, LangId = 1, Code = "Logout", Value = "Çıkış" },
                new Translate { Id = 156, LangId = 2, Code = "Logout", Value = "Logout" },
                new Translate { Id = 157, LangId = 1, Code = "Logs", Value = "Loglar" },
                new Translate { Id = 158, LangId = 2, Code = "Logs", Value = "Logs" },
                new Translate { Id = 159, LangId = 1, Code = "User", Value = "Kullanıcı" },
                new Translate { Id = 160, LangId = 2, Code = "User", Value = "User" },
                new Translate { Id = 161, LangId = 1, Code = "Status", Value = "Durum" },
                new Translate { Id = 162, LangId = 2, Code = "Status", Value = "Status" },
                new Translate { Id = 163, LangId = 1, Code = "Type", Value = "Tip" },
                new Translate { Id = 164, LangId = 2, Code = "Type", Value = "Type" },
                new Translate { Id = 165, LangId = 1, Code = "Level", Value = "Seviye" },
                new Translate { Id = 166, LangId = 2, Code = "Level", Value = "Level" },
                new Translate { Id = 167, LangId = 1, Code = "TimeStamp", Value = "Tarih" },
                new Translate { Id = 168, LangId = 2, Code = "TimeStamp", Value = "Time Stamp" },
                new Translate { Id = 169, LangId = 1, Code = "ExceptionMessage", Value = "Hata Mesajı" },
                new Translate { Id = 170, LangId = 2, Code = "ExceptionMessage", Value = "Exception Message" },
                new Translate { Id = 171, LangId = 1, Code = "GroupForm", Value = "Grup Formu" },
                new Translate { Id = 172, LangId = 2, Code = "GroupForm", Value = "Group Form" },
                new Translate { Id = 173, LangId = 1, Code = "GroupUsers", Value = "Gruptaki Kullanıcılar" },
                new Translate { Id = 174, LangId = 2, Code = "GroupUsers", Value = "Group Users" },
                new Translate { Id = 175, LangId = 1, Code = "GroupClaims", Value = "Grubun Yetkileri" },
                new Translate { Id = 176, LangId = 2, Code = "GroupClaims", Value = "Group Claims" },
                new Translate { Id = 177, LangId = 1, Code = "LanguageForm", Value = "Dil Formu" },
                new Translate { Id = 178, LangId = 2, Code = "LanguageForm", Value = "Language Form" },
                new Translate { Id = 179, LangId = 1, Code = "OperationClaimForm", Value = "Yetki Formu" },
                new Translate { Id = 180, LangId = 2, Code = "OperationClaimForm", Value = "Operation Claim Form" },
                new Translate { Id = 181, LangId = 1, Code = "TranslateForm", Value = "Çeviri Formu" },
                new Translate { Id = 182, LangId = 2, Code = "TranslateForm", Value = "Translate Form" },
                new Translate { Id = 183, LangId = 1, Code = "UserForm", Value = "Kullanıcı Formu" },
                new Translate { Id = 184, LangId = 2, Code = "UserForm", Value = "User Form" },
                new Translate { Id = 185, LangId = 1, Code = "ItemsPerPage", Value = "Sayfa başına kayıt:" },
                new Translate { Id = 186, LangId = 2, Code = "ItemsPerPage", Value = "Items per page:" },
                new Translate { Id = 187, LangId = 1, Code = "NextPage", Value = "Sonraki Sayfa" },
                new Translate { Id = 188, LangId = 2, Code = "NextPage", Value = "Next Page" },
                new Translate { Id = 189, LangId = 1, Code = "PreviousPage", Value = "Önceki Sayfa" },
                new Translate { Id = 190, LangId = 2, Code = "PreviousPage", Value = "Previous Page" },
                new Translate { Id = 191, LangId = 1, Code = "UnexpectedError", Value = "Beklenmeyen bir hata oluştu!" },
                new Translate { Id = 192, LangId = 2, Code = "UnexpectedError", Value = "An unexpected error occurred!" },
                new Translate { Id = 193, LangId = 1, Code = "RecordNotFound", Value = "Kayıt bulunamadı!" },
                new Translate { Id = 194, LangId = 2, Code = "RecordNotFound", Value = "Record not found!" },
                new Translate { Id = 195, LangId = 1, Code = "Yes", Value = "Evet" },
                new Translate { Id = 196, LangId = 2, Code = "Yes", Value = "Yes" },
                new Translate { Id = 197, LangId = 1, Code = "No", Value = "Hayır" },
                new Translate { Id = 198, LangId = 2, Code = "No", Value = "No" },
                new Translate { Id = 199, LangId = 1, Code = "OrderDefinition", Value = "Order Tanımlama" },
                new Translate { Id = 200, LangId = 2, Code = "OrderDefinition", Value = "Order Definition" },
                new Translate { Id = 201, LangId = 1, Code = "OrderNumber", Value = "Order Numarası" },
                new Translate { Id = 202, LangId = 2, Code = "OrderNumber", Value = "Order Number" },
                new Translate { Id = 203, LangId = 1, Code = "ModelName", Value = "Order Model Adı" },
                new Translate { Id = 204, LangId = 2, Code = "ModelName", Value = "Order Model Name" },
                new Translate { Id = 205, LangId = 1, Code = "FabricType", Value = "Order Kumaş Cinsi" },
                new Translate { Id = 206, LangId = 2, Code = "FabricType", Value = "Order Fabric Type" },
                new Translate { Id = 207, LangId = 1, Code = "MachineDefinition", Value = "Makine Tanımlama" },
                new Translate { Id = 208, LangId = 2, Code = "MachineDefinition", Value = "Machine Definition" },
                new Translate { Id = 209, LangId = 1, Code = "MachineName", Value = "Makine Adı" },
                new Translate { Id = 210, LangId = 2, Code = "MachineName", Value = "Machine Name" },
                new Translate { Id = 211, LangId = 1, Code = "MachineType", Value = "Makine Cinsi" },
                new Translate { Id = 212, LangId = 2, Code = "MachineType", Value = "Machine Type" },
                new Translate { Id = 213, LangId = 1, Code = "Washing", Value = "Yıkama" },
                new Translate { Id = 214, LangId = 2, Code = "Washing", Value = "Washing" },
                new Translate { Id = 215, LangId = 1, Code = "Drying", Value = "Kurutma" },
                new Translate { Id = 216, LangId = 2, Code = "Drying", Value = "Drying" },
                new Translate { Id = 217, LangId = 1, Code = "Squeezing", Value = "Sıkma" },
                new Translate { Id = 218, LangId = 2, Code = "Squeezing", Value = "Squeezing" },
                new Translate { Id = 219, LangId = 1, Code = "DefectDefinition", Value = "Hata Tanımlama" },
                new Translate { Id = 220, LangId = 2, Code = "DefectDefinition", Value = "Defect Definition" },
                new Translate { Id = 221, LangId = 1, Code = "DefectName", Value = "Hata Adı" },
                new Translate { Id = 222, LangId = 2, Code = "DefectName", Value = "Defect Name" },
                new Translate { Id = 223, LangId = 1, Code = "IsDefect", Value = "Hata mı?" },
                new Translate { Id = 224, LangId = 2, Code = "IsDefect", Value = "Is Defect?" },
                new Translate { Id = 225, LangId = 1, Code = "OrderIndex", Value = "Sıra Numarası" },
                new Translate { Id = 226, LangId = 2, Code = "OrderIndex", Value = "Order Index" },
                new Translate { Id = 227, LangId = 1, Code = "Section", Value = "Bölüm" },
                new Translate { Id = 228, LangId = 2, Code = "Section", Value = "Section" },
                new Translate { Id = 229, LangId = 1, Code = "ColorCode", Value = "Renk Kodu" },
                new Translate { Id = 230, LangId = 2, Code = "ColorCode", Value = "Color Code" },
                new Translate { Id = 231, LangId = 1, Code = "Ground", Value = "Zemin" },
                new Translate { Id = 232, LangId = 2, Code = "Ground", Value = "Ground" },
                new Translate { Id = 233, LangId = 1, Code = "Random", Value = "Random" },
                new Translate { Id = 234, LangId = 2, Code = "Random", Value = "Random" },
                new Translate { Id = 235, LangId = 1, Code = "EFlow", Value = "E-Flow" },
                new Translate { Id = 236, LangId = 2, Code = "EFlow", Value = "E-Flow" },
                new Translate { Id = 237, LangId = 1, Code = "Neutral", Value = "Nötr" },
                new Translate { Id = 238, LangId = 2, Code = "Neutral", Value = "Neutral" },
                new Translate { Id = 239, LangId = 1, Code = "QualityControl", Value = "Kalite Kontrol" },
                new Translate { Id = 240, LangId = 2, Code = "QualityControl", Value = "Quality Control" },
                new Translate { Id = 241, LangId = 1, Code = "Order", Value = "Order" },
                new Translate { Id = 242, LangId = 2, Code = "Order", Value = "Order" },
                new Translate { Id = 243, LangId = 1, Code = "WashingMachine", Value = "Yıkama Makinesi" },
                new Translate { Id = 244, LangId = 2, Code = "WashingMachine", Value = "Washing Machine" },
                new Translate { Id = 245, LangId = 1, Code = "DryingMachine", Value = "Kurutma Makinesi" },
                new Translate { Id = 246, LangId = 2, Code = "DryingMachine", Value = "Drying Machine" },
                new Translate { Id = 247, LangId = 1, Code = "SqueezingMachine", Value = "Sıkma Makinesi" },
                new Translate { Id = 248, LangId = 2, Code = "SqueezingMachine", Value = "Squeezing Machine" },
                new Translate { Id = 249, LangId = 1, Code = "Machinist", Value = "Makineci Adı" },
                new Translate { Id = 250, LangId = 2, Code = "Machinist", Value = "Machinist Name" },
                new Translate { Id = 251, LangId = 1, Code = "SectionManager", Value = "Bölüm Sorumlusu Adı" },
                new Translate { Id = 252, LangId = 2, Code = "SectionManager", Value = "Section Manager Name" },
                new Translate { Id = 253, LangId = 1, Code = "TotalProductCount", Value = "Toplam Ürün Adet" },
                new Translate { Id = 254, LangId = 2, Code = "TotalProductCount", Value = "Total Product Count" },
                new Translate { Id = 255, LangId = 1, Code = "TarpaulinNumber", Value = "Branda Numarası" },
                new Translate { Id = 256, LangId = 2, Code = "TarpaulinNumber", Value = "Tarpaulin Number" },
                new Translate { Id = 257, LangId = 1, Code = "Shift", Value = "Vardiya" },
                new Translate { Id = 258, LangId = 2, Code = "Shift", Value = "Shift" },
                new Translate { Id = 259, LangId = 1, Code = "Day", Value = "Gündüz" },
                new Translate { Id = 260, LangId = 2, Code = "Day", Value = "Day" },
                new Translate { Id = 261, LangId = 1, Code = "Night", Value = "Gece" },
                new Translate { Id = 262, LangId = 2, Code = "Night", Value = "Night" },
                new Translate { Id = 263, LangId = 1, Code = "SelectFromList", Value = "Lütfen listeden seçim yapın!" },
                new Translate { Id = 264, LangId = 2, Code = "SelectFromList", Value = "Please select from the list!" },
                new Translate { Id = 265, LangId = 1, Code = "InvalidNumber", Value = "Lütfen geçerli bir sayı girin!" },
                new Translate { Id = 266, LangId = 2, Code = "InvalidNumber", Value = "Please enter a valid number!" },
                new Translate { Id = 267, LangId = 1, Code = "StartControl", Value = "Kontrole Başla" },
                new Translate { Id = 268, LangId = 2, Code = "StartControl", Value = "Start Control" },
                new Translate { Id = 269, LangId = 1, Code = "ControlledProductCount", Value = "Kontrol Edilen Ürün Adet" },
                new Translate { Id = 270, LangId = 2, Code = "ControlledProductCount", Value = "Controlled Product Count" },
                new Translate { Id = 271, LangId = 1, Code = "DefectiveProductCount", Value = "Hatalı Ürün Adet" },
                new Translate { Id = 272, LangId = 2, Code = "DefectiveProductCount", Value = "Defective Product Count" },
                new Translate { Id = 273, LangId = 1, Code = "Count", Value = "Adet" },
                new Translate { Id = 274, LangId = 2, Code = "Count", Value = "Count" },
                new Translate { Id = 275, LangId = 1, Code = "Percent", Value = "Yüzde" },
                new Translate { Id = 276, LangId = 2, Code = "Percent", Value = "Percent" },
                new Translate { Id = 277, LangId = 1, Code = "TotalDefect", Value = "Toplam Hata" },
                new Translate { Id = 278, LangId = 2, Code = "TotalDefect", Value = "Total Defect" },
                new Translate { Id = 279, LangId = 1, Code = "SectionManagerEvaluation", Value = "Bölüm Sorumlusu Değerlendirme" },
                new Translate { Id = 280, LangId = 2, Code = "SectionManagerEvaluation", Value = "Section Manager Evaluation" },
                new Translate { Id = 281, LangId = 1, Code = "SendToCompletionControl", Value = "Tamamlama Kontrole Gönder" },
                new Translate { Id = 282, LangId = 2, Code = "SendToCompletionControl", Value = "Send To Completion Control" },
                new Translate { Id = 283, LangId = 1, Code = "SendToRepair", Value = "Tamire Gönder" },
                new Translate { Id = 284, LangId = 2, Code = "SendToRepair", Value = "Send To Repair" },
                new Translate { Id = 285, LangId = 1, Code = "Ship", Value = "Sevk Et" },
                new Translate { Id = 286, LangId = 2, Code = "Ship", Value = "Ship" },
                new Translate { Id = 287, LangId = 1, Code = "SaveSuccessful", Value = "Kayıt Başarılı" },
                new Translate { Id = 288, LangId = 2, Code = "SaveSuccessful", Value = "Saved Successfully" },
                new Translate { Id = 289, LangId = 1, Code = "BackToHome", Value = "Anasayfaya Dön" },
                new Translate { Id = 290, LangId = 2, Code = "BackToHome", Value = "Back To Home" },
                new Translate { Id = 291, LangId = 1, Code = "StayOnThisPage", Value = "Bu Sayfada Kal" },
                new Translate { Id = 292, LangId = 2, Code = "StayOnThisPage", Value = "Stay On This Page" },
                new Translate { Id = 293, LangId = 1, Code = "TotalProductCountExceeded", Value = "Kontrol edilen adet toplam ürün adetini geçemez!" },
                new Translate { Id = 294, LangId = 2, Code = "TotalProductCountExceeded", Value = "Controlled count can not exceed the total product count!" },
                new Translate { Id = 295, LangId = 1, Code = "MinimumControlCount", Value = "Kontrol edilen adet toplam ürün adetinin %10'undan az olamaz!" },
                new Translate { Id = 296, LangId = 2, Code = "MinimumControlCount", Value = "Controlled count can not be less than 10% of the total product count!" }
            };

            foreach (var translate in translates)
            {
                translate.CreatedDate = SeedDate;
                translate.LastUpdatedDate = SeedDate;
            }

            return translates;
        }
    }
}