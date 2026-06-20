using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.ML;
using UseImageClassificationModel.Dtos;

namespace UseImageClassificationModel.Controllers
{
    public class HomeController : Controller
    {
        private readonly
          PredictionEnginePool
          <ImageInput,
          ImagePrediction> _predictionEngine;
        public HomeController(
          PredictionEnginePool
          <ImageInput,
          ImagePrediction> predictionEngine)
        {
            _predictionEngine = predictionEngine;
        }   

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(IFormFile image)
        {
            if (image != null && image.Length > 0)
            {
                string uploadsFolder =Path.Combine(Directory.GetCurrentDirectory(),
        "Uploads");

                if (!Directory.Exists(
                    uploadsFolder))
                {
                    Directory.CreateDirectory(
                    uploadsFolder);
                }

                string filePath =
                Path.Combine(
                uploadsFolder,
                image.FileName);

                using (var stream =
                new FileStream(
                filePath,
                FileMode.Create))
                {
                    image.CopyTo(stream);
                }

                var input =
                new ImageInput()
                {
                    ImagePath = filePath,
                    Label=""
                };

                var result =
                _predictionEngine
                .Predict(
                    modelName: "AnimalClassifier",
                    example: input);

                ViewBag.Result = result.PredictedLabel;
               // ViewBag.Scores = result.Score[0];
                
            }
            else
            {
                ViewBag.Result = "Please upload an image.";
            }
            return View();
        }

    }
}
