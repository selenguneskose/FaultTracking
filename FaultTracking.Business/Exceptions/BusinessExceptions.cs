namespace FaultTracking.Business.Exceptions;

// Is kuralina aykiri istek (ornegin e-posta zaten kayitli) -> API'de 400
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
}

// Aranan kayit yok -> API'de 404
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

// Giris bilgileri yanlis -> API'de 401
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message) { }
}

// Giris yapmis ama bu isleme yetkisi yok -> API'de 403
public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message) { }
}
