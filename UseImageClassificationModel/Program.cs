using Microsoft.Extensions.ML;
using UseImageClassificationModel.Dtos;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services
.AddPredictionEnginePool
<ImageInput, ImagePrediction>()
.FromFile(
modelName: "AnimalClassifier",
filePath: "MLModels/AnimalClassifier.zip",
watchForChanges: true);
var app = builder.Build();
app.MapDefaultControllerRoute();
app.Run();