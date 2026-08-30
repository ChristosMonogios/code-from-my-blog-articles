using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace PostmanAndWebApiCallsArticle.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        [HttpPost]
        [Route(nameof(PostWithModelWithFromBody))]
        public ActionResult<string> PostWithModelWithFromBody([FromBody] TestModel model)
        {
            return model.FirstName;
        }

        [HttpPost]
        [Route(nameof(PostWithModelWithoutFromBody))]
        public ActionResult<string> PostWithModelWithoutFromBody(TestModel model)
        {
            return model.FirstName;
        }

        [HttpPost("{id}/PostWithGetParameterAndModelWithFromBody")]
        [Route(nameof(PostWithGetParameterAndModelWithFromBody))]
        public ActionResult<string> PostWithGetParameterAndModelWithFromBody(int id, [FromBody] TestModel model)
        {
            return model.FirstName;
        }

        [HttpPost("{id}/PostWithGetParameterAndPrimitiveWithFromBody")]
        [Route(nameof(PostWithGetParameterAndPrimitiveWithFromBody))]
        public ActionResult<string> PostWithGetParameterAndPrimitiveWithFromBody(int id, [FromBody] string firstName)
        {
            return firstName;
        }

        [HttpPost("{id}/PostWithPrimitiveWithFromForm")]
        [Route(nameof(PostWithPrimitiveWithFromForm))]
        public ActionResult<string> PostWithPrimitiveWithFromForm(int id, [FromForm] string firstName)
        {
            return firstName;
        }


        [HttpPost("{id}/PostWithModelWithFromForm")]
        [Route(nameof(PostWithModelWithFromForm))]
        public ActionResult<string> PostWithModelWithFromForm(int id, [FromForm] TestModel model)
        {
            return model.FirstName + " " + model.LastName;
        }

    }

    public class TestModel
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }
    }
}
