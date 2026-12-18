using AutoMapper;
using Car_Application;
using Car_Application.DTOs;
using Car_Application.WriteDtos;
using Car_Infrastructure;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace Car_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly IRepository<Customer> _repository;
        private readonly IMapper _mapper;
        private readonly RentalService _rentalService;
        private readonly ILogger _logger;

        public CustomersController(IRepository<Customer> repository,IMapper mapper,
            RentalService rentalService,ILogger logger)
        {
            _repository = repository;
             _mapper = mapper;
            _rentalService = rentalService;
            _logger = logger;
        }

        [HttpGet]

        public ActionResult GetAll()
        {
            var customers= _repository.GetAll();
            var customersDto =_mapper.Map<IEnumerable<CustomerDto>>(customers);

            return Ok(customersDto);
        }
        [HttpGet("{customerId}")]

        public ActionResult GetById(int customerId)
        {
            var customer = _repository.GetById(customerId);
            if (customer == null)
            {
                return NotFound();
            }

            return Ok(customer);
        }
        public ActionResult Delete(int customerId)
        {
           var customer= _repository.GetById(customerId);
            if (customer == null)
            {
                return NotFound(new { message = "الزبون المطلوب غير موجود." });

            }
            _repository.Delete(customerId);
           return NoContent();
        }


        /// <summary>
        /// تعديل بيانات زبون محدد بشكل كلي
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] CreateCustomerDto updateDto)
        {
            var existingCustomer = _repository.GetById(id);
            if (existingCustomer == null)
            {
                return NotFound(new
                {
                    Message = "الزبون المطلوب غير موجود."
                });
            }

            _mapper.Map(updateDto, existingCustomer);
            _repository.Update(existingCustomer);

            return NoContent();
        }


        [HttpPatch("{customerId}")]
        public IActionResult Patch(
          int customerId,
          JsonPatchDocument<Customer> patchDocument)
        {
            var updated = _repository.Patch(customerId, patchDocument);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "الزبون المطلوب غير موجود."
                });
            }

            return NoContent();
        }



        [HttpPost]
        public ActionResult Create(CreateCustomerDto customerDto)
        {
            var customer=_mapper.Map<Customer>(customerDto);
            _repository.Add(customer);
            var createdDto = _mapper.Map<CustomerDto>(customer);
            return CreatedAtAction(nameof(GetById), new { id = customer.ID }, createdDto);

        }



        [HttpGet("{customerId}/vehicles")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<VehicleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetCustomerRentedVehicles(int customerId)
        {
            var vehicles = _rentalService.GetVehiclesByCustomerId(customerId);

            if (vehicles == null)
            {
                return NotFound(new
                {
                    Message = $"Customer with id {customerId} was not found."
                });
            }

            return Ok(_mapper.Map<IEnumerable<VehicleDto>>(vehicles));
        }
    }
}
