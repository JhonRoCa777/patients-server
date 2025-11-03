namespace Domain.Exceptions.Types
{
    public class PatientBadRequestException(string Message) : GeneralException(Message) { }

    public class PatientNotFoundException() : UnauthorizedException("Paciente NO Registrado") { }

    public class PatientNotActiveException() : GeneralException("Paciente Inactivo") { }

    public class PatientNotAuthException() : ForbiddenException("Paciente Debe Realizar Login") { }

    public class PatientExistsException() : ForbiddenException("Paciente Ya Registrado") { }

    public class PatientConcurrentException(string Message) : ConcurrentException(Message) { }
}