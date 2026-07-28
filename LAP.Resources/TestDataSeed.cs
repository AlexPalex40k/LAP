using System.Text.Json;

namespace LAP.Resources;

internal static class TestDataSeed
{
    public static IEnumerable<TestDataRecord> CreateRecords()
    {
        foreach ((string dataSet, string json) in DataSets)
        {
            using JsonDocument document = JsonDocument.Parse(json);
            int position = 0;

            foreach (JsonElement item in document.RootElement.EnumerateArray())
            {
                yield return new TestDataRecord
                {
                    DataSet = dataSet,
                    Position = position++,
                    Payload = item.GetRawText()
                };
            }
        }
    }

    private static IReadOnlyDictionary<string, string> DataSets =>
        new Dictionary<string, string>
        {
            [TestData.AllPatientsFile] =
                """
                [
                  {
                    "IsSelected": false,
                    "Id": 1,
                    "PatientName": "Ivan Ivanov",
                    "Barcode": "BC001",
                    "AnalysisDate": "2025-04-01T09:00:00",
                    "MedicalCard": "MC001",
                    "Gender": "Male",
                    "BirthDate": "1980-01-15T00:00:00",
                    "RegisteredDate": "2025-03-15T10:00:00",
                    "City": "Moscow",
                    "Address": "Lenina Street 10",
                    "Document": "Passport AA123456",
                    "Phone": "+7-495-1234567",
                    "Email": "ivan.ivanov@example.com",
                    "AnalysisHistory": [
                      {"Date":"2025-04-01T09:00:00","Type":"Blood Test","Result":"Normal"}
                    ]
                  },
                  {
                    "IsSelected": false,
                    "Id": 2,
                    "PatientName": "Petr Petrov",
                    "Barcode": "BC002",
                    "AnalysisDate": "2025-04-02T10:30:00",
                    "MedicalCard": "MC002",
                    "Gender": "Male",
                    "BirthDate": "1975-06-20T00:00:00",
                    "RegisteredDate": "2025-03-16T11:00:00",
                    "City": "Saint Petersburg",
                    "Address": "Nevsky Prospect 20",
                    "Document": "Passport BB654321",
                    "Phone": "+7-812-7654321",
                    "Email": "petr.petrov@example.com",
                    "AnalysisHistory": [
                      {"Date":"2025-04-02T10:30:00","Type":"Urine Analysis","Result":"Slight deviations"}
                    ]
                  },
                  {
                    "IsSelected": false,
                    "Id": 3,
                    "PatientName": "Sergey Sidorov",
                    "Barcode": "BC003",
                    "AnalysisDate": "2025-04-03T08:45:00",
                    "MedicalCard": "MC003",
                    "Gender": "Male",
                    "BirthDate": "1990-03-10T00:00:00",
                    "RegisteredDate": "2025-03-17T09:30:00",
                    "City": "Kazan",
                    "Address": "Bauman Street 5",
                    "Document": "Passport CC789012",
                    "Phone": "+7-843-9876543",
                    "Email": "sergey.sidorov@example.com",
                    "AnalysisHistory": [
                      {"Date":"2025-04-03T08:45:00","Type":"X-ray","Result":"No pathology"}
                    ]
                  },
                  {
                    "IsSelected": false,
                    "Id": 4,
                    "PatientName": "Alexey Smirnov",
                    "Barcode": "BC004",
                    "AnalysisDate": "2025-04-04T11:00:00",
                    "MedicalCard": "MC004",
                    "Gender": "Male",
                    "BirthDate": "1985-11-05T00:00:00",
                    "RegisteredDate": "2025-03-18T12:00:00",
                    "City": "Novosibirsk",
                    "Address": "Lenina Avenue 15",
                    "Document": "Passport DD345678",
                    "Phone": "+7-383-1122334",
                    "Email": "alexey.smirnov@example.com",
                    "AnalysisHistory": [
                      {"Date":"2025-04-04T11:00:00","Type":"CT Scan","Result":"Normal"}
                    ]
                  },
                  {
                    "IsSelected": false,
                    "Id": 5,
                    "PatientName": "Dmitry Volkov",
                    "Barcode": "BC005",
                    "AnalysisDate": "2025-04-05T14:15:00",
                    "MedicalCard": "MC005",
                    "Gender": "Male",
                    "BirthDate": "1978-09-12T00:00:00",
                    "RegisteredDate": "2025-03-19T08:00:00",
                    "City": "Yekaterinburg",
                    "Address": "Sovetskaya Street 7",
                    "Document": "Passport EE901234",
                    "Phone": "+7-343-5566778",
                    "Email": "dmitry.volkov@example.com",
                    "AnalysisHistory": [
                      {"Date":"2025-04-05T14:15:00","Type":"MRI","Result":"Borderline"}
                    ]
                  },
                  {
                    "IsSelected": false,
                    "Id": 6,
                    "PatientName": "Olga Kuznetsova",
                    "Barcode": "BC006",
                    "AnalysisDate": "2025-04-06T09:30:00",
                    "MedicalCard": "MC006",
                    "Gender": "Female",
                    "BirthDate": "1982-04-22T00:00:00",
                    "RegisteredDate": "2025-03-20T10:30:00",
                    "City": "Krasnodar",
                    "Address": "Kirova Street 33",
                    "Document": "Passport FF567890",
                    "Phone": "+7-861-9988776",
                    "Email": "olga.kuznetsova@example.com",
                    "AnalysisHistory": [
                      {"Date":"2025-04-06T09:30:00","Type":"Blood Test","Result":"Normal"}
                    ]
                  },
                  {
                    "IsSelected": false,
                    "Id": 7,
                    "PatientName": "Maria Ivanova",
                    "Barcode": "BC007",
                    "AnalysisDate": "2025-04-07T10:45:00",
                    "MedicalCard": "MC007",
                    "Gender": "Female",
                    "BirthDate": "1995-02-28T00:00:00",
                    "RegisteredDate": "2025-03-21T11:15:00",
                    "City": "Sochi",
                    "Address": "Pushkin Street 20",
                    "Document": "Passport GG123789",
                    "Phone": "+7-862-3344556",
                    "Email": "maria.ivanova@example.com",
                    "AnalysisHistory": [
                      {"Date":"2025-04-07T10:45:00","Type":"Ultrasound","Result":"Normal"}
                    ]
                  },
                  {
                    "IsSelected": false,
                    "Id": 8,
                    "PatientName": "Elena Petrova",
                    "Barcode": "BC008",
                    "AnalysisDate": "2025-04-08T08:00:00",
                    "MedicalCard": "MC008",
                    "Gender": "Female",
                    "BirthDate": "1988-07-14T00:00:00",
                    "RegisteredDate": "2025-03-22T09:00:00",
                    "City": "Vladivostok",
                    "Address": "Sovietskaya Street 25",
                    "Document": "Passport HH456123",
                    "Phone": "+7-423-6677889",
                    "Email": "elena.petrova@example.com",
                    "AnalysisHistory": [
                      {"Date":"2025-04-08T08:00:00","Type":"ECG","Result":"Normal"}
                    ]
                  },
                  {
                    "IsSelected": false,
                    "Id": 9,
                    "PatientName": "Andrey Fedorov",
                    "Barcode": "BC009",
                    "AnalysisDate": "2025-04-09T12:30:00",
                    "MedicalCard": "MC009",
                    "Gender": "Male",
                    "BirthDate": "1970-12-05T00:00:00",
                    "RegisteredDate": "2025-03-23T14:00:00",
                    "City": "Nizhny Novgorod",
                    "Address": "Gagarina Street 8",
                    "Document": "Passport II789012",
                    "Phone": "+7-831-3344556",
                    "Email": "andrey.fedorov@example.com",
                    "AnalysisHistory": [
                      {"Date":"2025-04-09T12:30:00","Type":"X-ray","Result":"Normal"}
                    ]
                  },
                  {
                    "IsSelected": false,
                    "Id": 10,
                    "PatientName": "Natalia Sokolova",
                    "Barcode": "BC010",
                    "AnalysisDate": "2025-04-10T15:00:00",
                    "MedicalCard": "MC010",
                    "Gender": "Female",
                    "BirthDate": "1992-11-11T00:00:00",
                    "RegisteredDate": "2025-03-24T16:00:00",
                    "City": "Rostov-on-Don",
                    "Address": "Gogol Street 12",
                    "Document": "Passport JJ345678",
                    "Phone": "+7-863-5566778",
                    "Email": "natalia.sokolova@example.com",
                    "AnalysisHistory": [
                      {"Date":"2025-04-10T15:00:00","Type":"Laboratory Analysis","Result":"Borderline"}
                    ]
                  }
                ]
                """,
            [TestData.DeviceDataFile] =
                """
                [
                  {"IsSelected":true,"Id":0,"Name":"Гематологический Анализатор","ConnectionType":0,"DeviceType":1,"IPAddress":"","Port":"9010","UsbPort":"","BaudRate":"","DataBits":"","Parity":"","StopBits":"","FlowControl":"","DisplayName":"Гематологический Анализатsор"},
                  {"IsSelected":true,"Id":0,"Name":"Гематологический Анализатор","ConnectionType":0,"DeviceType":0,"IPAddress":"","Port":"","UsbPort":"","BaudRate":"","DataBits":"","Parity":"","StopBits":"","FlowControl":"","DisplayName":"Гематологический Анализатор"}
                ]
                """,
            [TestData.ResearchAnalysisFile] =
                """
                [
                  {"Id":1,"SampleNumber":"SN001","Created":"2025-04-01T08:30:00","Biomaterial":"Кровь","Priority":"Высокий","Department":"Гематология","Requested":"Общий анализ крови","ObtainedResults":"Нормальные показатели","History":"Первичный анализ","IsSelected":true},
                  {"Id":2,"SampleNumber":"SN002","Created":"2025-04-01T09:15:00","Biomaterial":"Моча","Priority":"Средний","Department":"Неврология","Requested":"Анализ мочи","ObtainedResults":"Легкие отклонения","History":"Повторный анализ","IsSelected":true},
                  {"Id":3,"SampleNumber":"SN003","Created":"2025-04-01T10:00:00","Biomaterial":"Слюна","Priority":"Низкий","Department":"Отоларингология","Requested":"Бактериологический посев","ObtainedResults":"Без патологии","History":"Профилактический тест","IsSelected":false},
                  {"Id":4,"SampleNumber":"SN004","Created":"2025-04-01T10:45:00","Biomaterial":"Кровь","Priority":"Высокий","Department":"Кардиология","Requested":"Липидограмма","ObtainedResults":"Нормальные уровни","History":"Повторное исследование","IsSelected":false},
                  {"Id":5,"SampleNumber":"SN005","Created":"2025-04-01T11:30:00","Biomaterial":"Моча","Priority":"Средний","Department":"Урология","Requested":"Общий анализ мочи","ObtainedResults":"Незначительные отклонения","History":"Ежедневное обследование","IsSelected":false},
                  {"Id":6,"SampleNumber":"SN006","Created":"2025-04-01T12:15:00","Biomaterial":"Кровь","Priority":"Высокий","Department":"Эндокринология","Requested":"Глюкозотолерантный тест","ObtainedResults":"Пограничные значения","History":"Скрининг","IsSelected":false},
                  {"Id":7,"SampleNumber":"SN007","Created":"2025-04-01T13:00:00","Biomaterial":"Кровь","Priority":"Низкий","Department":"Иммунология","Requested":"Определение иммуноглобулинов","ObtainedResults":"Нормальные показатели","History":"Первичное обследование","IsSelected":false},
                  {"Id":8,"SampleNumber":"SN008","Created":"2025-04-01T13:45:00","Biomaterial":"Моча","Priority":"Средний","Department":"Нефрология","Requested":"Биохимический анализ мочи","ObtainedResults":"Легкие отклонения","History":"Профилактическое обследование","IsSelected":false},
                  {"Id":9,"SampleNumber":"SN009","Created":"2025-04-01T14:30:00","Biomaterial":"Кровь","Priority":"Высокий","Department":"Гематология","Requested":"Исследование свертываемости","ObtainedResults":"Норма","History":"Контрольный анализ","IsSelected":false},
                  {"Id":10,"SampleNumber":"SN010","Created":"2025-04-01T15:15:00","Biomaterial":"Кровь","Priority":"Средний","Department":"Диабетология","Requested":"Глюкоза крови","ObtainedResults":"Пограничные значения","History":"Регулярное обследование","IsSelected":false}
                ]
                """,
            [TestData.ProcessDataFile] =
                """
                [
                  {"Process":"2020002","Status":"Завершен","StartTime":"2024-03-11T09:00:00","EndDate":"2024-09-01T09:00:00","Employees":"2","Description":"Sputnik V"},
                  {"Process":"2023105","Status":"В процессе","StartTime":"2025-10-01T08:30:00","EndDate":"2028-05-15T12:00:00","Employees":"5","Description":"Производство реагентов для анализа крови"},
                  {"Process":"2024077","Status":"Запланирован","StartTime":"2024-11-01T10:00:00","EndDate":"2024-11-01T10:00:00","Employees":"3","Description":"Проверка нового вакцины"},
                  {"Process":"2025110","Status":"В процессе","StartTime":"2026-03-15T09:00:00","EndDate":"2027-12-20T17:30:00","Employees":"4","Description":"Калибровка анализаторов на новом участке"},
                  {"Process":"2025099","Status":"Отменен","StartTime":"2025-03-01T08:00:00","EndDate":"2025-09-10T18:00:00","Employees":"1","Description":"Проверка логистических процедур"}
                ]
                """,
            [TestData.ResearchResultsFile] =
                """
                [
                  {"Parameter":"Hemoglobin","Value":"142","Unit":"g/L","ReferenceRange":"130–170"},
                  {"Parameter":"Glucose","Value":"5.3","Unit":"mmol/L","ReferenceRange":"3.9–6.1"},
                  {"Parameter":"Cholesterol","Value":"4.8","Unit":"mmol/L","ReferenceRange":"<5.0"},
                  {"Parameter":"Creatinine","Value":"88","Unit":"µmol/L","ReferenceRange":"62–115"},
                  {"Parameter":"ALT (Alanine aminotransferase)","Value":"32","Unit":"U/L","ReferenceRange":"0–41"}
                ]
                """,
            [TestData.WarehouseProcurementFile] =
                """
                [
                  {"Name":"Реагент A","Category":"Реагенты","Quantity":120,"Unit":"л","Location":"P1-3-12","LastDelivery":"2025-10-10","NextReorder":"2025-11-01","Comment":"Ок"},
                  {"Name":"Фильтр B","Category":"Запчасти","Quantity":15,"Unit":"шт","Location":"P3-1-04","LastDelivery":"2025-09-20","NextReorder":"2025-10-30","Comment":"Треб. заказ"},
                  {"Name":"Контейнер C","Category":"Расходники","Quantity":200,"Unit":"шт","Location":"P2-5-20","LastDelivery":"2025-10-05","NextReorder":"2025-10-26","Comment":"+100 в пути"}
                ]
                """,
            [TestData.WarehouseProductionFile] =
                """
                [
                  {"Name":"Реагент для анализатора A","Category":"Реагенты","Quantity":185.0,"Unit":"л","Location":"Сектор P-1 / Ряд 3 / Ячейка 12","LastDelivery":"2025-10-01T00:00:00","NextReorder":"2025-10-21T00:00:00","Comment":"Запаса достаточно примерно на 3 недели"},
                  {"Name":"Комплект фильтров высокого давления","Category":"Запасные части","Quantity":28.0,"Unit":"шт","Location":"Сектор P-3 / Ряд 1 / Ячейка 04","LastDelivery":"2025-09-17T00:00:00","NextReorder":"2025-11-16T00:00:00","Comment":"Используется на линии B; проверить совместимость перед установкой"},
                  {"Name":"Контейнеры для биологических отходов","Category":"Расходные материалы","Quantity":320.0,"Unit":"шт","Location":"Сектор P-2 / Ряд 5 / Ячейка 20","LastDelivery":"2025-10-05T00:00:00","NextReorder":"2025-10-26T00:00:00","Comment":"Дополнительно заказано 100 шт, ожидается поставка на следующей неделе"}
                ]
                """,
            [TestData.ReportSectionsFile] =
                """
                [
                  {"TitleRu":"Сводка производительности","TitleEn":"Production Overview","DescriptionRu":"Ключевые показатели эффективности за последние 30 дней.","DescriptionEn":"Key efficiency indicators for the past 30 days.","Metrics":[{"NameRu":"Среднее время цикла","NameEn":"Average Cycle Time","Value":"5 м 20 сек","CommentaryRu":"Снижение на 8% по сравнению с прошлым месяцем.","CommentaryEn":"Down by 8% versus previous month."},{"NameRu":"Загрузка оборудования","NameEn":"Equipment Utilization","Value":"87%","CommentaryRu":"Стабильность выше порогового значения.","CommentaryEn":"Stability above the target threshold."},{"NameRu":"Доля дефектов","NameEn":"Defect Rate","Value":"1.2%","CommentaryRu":"Рост связан с вводом новой линии.","CommentaryEn":"Increase linked to new line commissioning."}]},
                  {"TitleRu":"Лабораторные SLA","TitleEn":"Laboratory SLAs","DescriptionRu":"Показатели своевременности выполнения исследований.","DescriptionEn":"Timeliness metrics for laboratory studies.","Metrics":[{"NameRu":"Исследования в срок","NameEn":"On-Time Studies","Value":"94%","CommentaryRu":"Цель на квартал: 96%.","CommentaryEn":"Quarter target: 96%."},{"NameRu":"Средний TAT","NameEn":"Average TAT","Value":"9 ч 15 мин","CommentaryRu":"Снижен на 40 минут по сравнению с прошлым месяцем.","CommentaryEn":"Reduced by 40 minutes month-over-month."}]},
                  {"TitleRu":"Финансовые показатели","TitleEn":"Financial Highlights","DescriptionRu":"Обновление по выручке и экономии затрат.","DescriptionEn":"Update on revenue and cost savings.","Metrics":[{"NameRu":"Выручка","NameEn":"Revenue","Value":"12.4 млн ₽","CommentaryRu":"Рост на 6% благодаря новым контрактам.","CommentaryEn":"Increase of 6% driven by new contracts."},{"NameRu":"Экономия","NameEn":"Cost Savings","Value":"1.1 млн ₽","CommentaryRu":"Оптимизация закупок реагентов.","CommentaryEn":"Reagent procurement optimization."}]}
                ]
                """
        };

}
