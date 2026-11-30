using System.Web.Http;
using SmartCampusPortal.DAL;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Controllers
{
    // Web API controller: same data, returned as JSON for other apps
    [RoutePrefix("api/ServiceApi")]
    public class ServiceApiController : ApiController
    {
        private readonly ServiceRequestDAL _dal = new ServiceRequestDAL();

        // GET: api/ServiceApi?search=wifi&status=Pending
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll(string search = null, string status = null)
        {
            return Ok(_dal.GetAll(search, status));
        }

        // GET: api/ServiceApi/1
        [HttpGet]
        [Route("{id:int}", Name = "GetServiceRequestById")]
        public IHttpActionResult GetById(int id)
        {
            ServiceRequest request = _dal.GetById(id);
            if (request == null)
            {
                return NotFound();
            }
            return Ok(request);
        }

        // GET: api/ServiceApi/Summary
        [HttpGet]
        [Route("Summary")]
        public IHttpActionResult GetSummary()
        {
            return Ok(_dal.GetSummary());
        }

        // POST: api/ServiceApi
        [HttpPost]
        [Route("")]
        public IHttpActionResult Create(ServiceRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request body is required.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            request.RequestId = _dal.Insert(request);
            return CreatedAtRoute("GetServiceRequestById", new { id = request.RequestId }, request);
        }

        // PUT: api/ServiceApi/1
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Update(int id, ServiceRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request body is required.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            request.RequestId = id;
            if (!_dal.Update(request))
            {
                return NotFound();
            }
            return Ok(request);
        }

        // DELETE: api/ServiceApi/1
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            if (!_dal.Delete(id))
            {
                return NotFound();
            }
            return Ok("Service request deleted.");
        }
    }
}
