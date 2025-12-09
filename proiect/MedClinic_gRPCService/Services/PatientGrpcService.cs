using Grpc.Core;
using MedClinic.Data;
using MedClinic.Models;
using Microsoft.EntityFrameworkCore;

namespace MedClinic_gRPCService.Services
{
    public class PatientGrpcService : PatientService.PatientServiceBase
    {
        private readonly MedClinicContext _context;
        public PatientGrpcService(MedClinicContext context)
        {
            _context = context;
        }
        public override async Task<PatientList> GetAll(Empty request, ServerCallContext context)
        {
            var pl = new PatientList();
            var patients = await _context.Patient.Select(p => new PatientModel
            {
                Id = p.ID,
                Name = p.Name,
                Email = p.Email,
                Age = p.Age
            }).ToListAsync();
            pl.Item.AddRange(patients);
            return pl;
        }
        public override async Task<PatientModel> Get(PatientId request, ServerCallContext context)
        {
            var p = await _context.Patient.FindAsync(request.Id);
            if (p == null)
            {
                return new PatientModel();
            }
            return new PatientModel
            {
                Id = p.ID,
                Name = p.Name,
                Email = p.Email,
                Age = p.Age
            };
        }
        public override async Task<Empty> Insert(PatientModel request, ServerCallContext context)
        {
            var patient = new Patient
            {
                Name = request.Name,
                Email = request.Email,
                Age = request.Age
            };
            _context.Patient.Add(patient);
            await _context.SaveChangesAsync();
            
            return new Empty();
        }
        public override async Task<PatientModel> Update(PatientModel request, ServerCallContext context)
        {
            var patient = await _context.Patient.FindAsync(request.Id);
            if (patient != null)
            {
                patient.Name = request.Name;
                patient.Email = request.Email;
                patient.Age = request.Age;
                await _context.SaveChangesAsync();
            }
            return request;
        }
        public override async Task<Empty> Delete(PatientId request, ServerCallContext context)
        {
            var patient = await _context.Patient.FindAsync(request.Id);
            if (patient != null)
            {
                _context.Patient.Remove(patient);
                await _context.SaveChangesAsync();
            }
            return new Empty();
        }
    }
}
