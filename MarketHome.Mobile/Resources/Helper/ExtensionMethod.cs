namespace MarketHome.Mobile.Resources.Helper
{
    public static class ExtensionMethod
    {
        public static ImageSource GetImageSourceFromBase64String(this string base64)
        {
            if (base64 == null)
            {
                return null;
            }
            var imageParts = base64.Split(',').ToList<string>();
            byte[] Base64Stream = Convert.FromBase64String(imageParts[1]);
            return ImageSource.FromStream(() => new MemoryStream(Base64Stream));
        }
    }
}
