namespace TourDestination_VisitorFeed_App.Data
{
    /// <summary>
    /// Philippine Standard Geographic Code (PSGC) reference list of cities, municipalities,
    /// and provinces from the Philippine Statistics Authority (PSA) for location search.
    /// </summary>
    public static class PsgcLocations
    {
        public static readonly string[] Locations =
        {
            // Metro Manila (NCR)
            "Caloocan, Metro Manila", "Las Piñas, Metro Manila", "Makati, Metro Manila",
            "Malabon, Metro Manila", "Mandaluyong, Metro Manila", "Manila, Metro Manila",
            "Marikina, Metro Manila", "Muntinlupa, Metro Manila", "Navotas, Metro Manila",
            "Parañaque, Metro Manila", "Pasay, Metro Manila", "Pasig, Metro Manila",
            "Pateros, Metro Manila", "Quezon City, Metro Manila", "San Juan, Metro Manila",
            "Taguig, Metro Manila", "Valenzuela, Metro Manila", "Ermita, Manila",
            "Intramuros, Manila",

            // Cordillera Administrative Region (CAR)
            "Baguio City, Benguet", "Bokod, Benguet", "Itogon, Benguet", "La Trinidad, Benguet",
            "Sagada, Mountain Province", "Banaue, Ifugao", "Bontoc, Mountain Province",
            "Tabuk City, Kalinga", "Bangued, Abra",

            // Ilocos Region (Region I)
            "Laoag City, Ilocos Norte", "Pagudpud, Ilocos Norte", "Batac City, Ilocos Norte",
            "Vigan City, Ilocos Sur", "Candon City, Ilocos Sur", "San Fernando City, La Union",
            "San Juan, La Union", "Alaminos City, Pangasinan", "Bolinao, Pangasinan",
            "Dagupan City, Pangasinan", "Lingayen, Pangasinan",

            // Cagayan Valley (Region II)
            "Tuguegarao City, Cagayan", "Santa Ana, Cagayan", "Ilagan City, Isabela",
            "Santiago City, Isabela", "Cauayan City, Isabela", "Basco, Batanes",
            "Bayombong, Nueva Vizcaya",

            // Central Luzon (Region III)
            "Baler, Aurora", "Subic, Zambales", "Olongapo City, Zambales", "Iba, Zambales",
            "San Antonio, Zambales", "Angeles City, Pampanga", "San Fernando City, Pampanga",
            "Clark, Pampanga", "Malolos City, Bulacan", "Meycauayan City, Bulacan",
            "San Jose del Monte, Bulacan", "Balanga City, Bataan", "Mariveles, Bataan",
            "Cabanatuan City, Nueva Ecija", "Tarlac City, Tarlac",

            // CALABARZON (Region IV-A)
            "Tagaytay City, Cavite", "Cavite City, Cavite", "Bacoor City, Cavite",
            "Dasmariñas City, Cavite", "Imus City, Cavite", "Calamba City, Laguna",
            "Los Baños, Laguna", "Pagsanjan, Laguna", "San Pablo City, Laguna",
            "Santa Rosa City, Laguna", "Batangas City, Batangas", "Lipa City, Batangas",
            "Nasugbu, Batangas", "Mabini, Batangas", "San Juan, Batangas",
            "Antipolo City, Rizal", "Tanay, Rizal", "Taytay, Rizal",
            "Lucena City, Quezon", "Tayabas City, Quezon", "Real, Quezon",

            // MIMAROPA (Region IV-B)
            "Puerto Princesa City, Palawan", "El Nido, Palawan", "Coron, Palawan",
            "San Vicente, Palawan", "Puerto Galera, Oriental Mindoro", "Calapan City, Oriental Mindoro",
            "Boac, Marinduque", "Romblon, Romblon", "Odiongan, Romblon",

            // Bicol Region (Region V)
            "Legazpi City, Albay", "Daraga, Albay", "Tabaco City, Albay",
            "Naga City, Camarines Sur", "Caramoan, Camarines Sur", "Iriga City, Camarines Sur",
            "Daet, Camarines Norte", "Sorsogon City, Sorsogon", "Donsol, Sorsogon",
            "Virac, Catanduanes", "Masbate City, Masbate",

            // Western Visayas (Region VI)
            "Malay, Aklan", "Boracay, Malay, Aklan", "Kalibo, Aklan",
            "Iloilo City, Iloilo", "Miagao, Iloilo", "Carles, Iloilo",
            "Bacolod City, Negros Occidental", "Silay City, Negros Occidental",
            "Sipalay City, Negros Occidental", "Roxas City, Capiz",
            "Jordan, Guimaras", "San Jose de Buenavista, Antique",

            // Central Visayas (Region VII)
            "Cebu City, Cebu", "Lapu-Lapu City, Cebu", "Mandaue City, Cebu",
            "Badian, Cebu", "Moalboal, Cebu", "Oslob, Cebu", "Bantayan, Cebu",
            "Daanbantayan, Cebu", "Tagbilaran City, Bohol", "Panglao, Bohol",
            "Carmen, Bohol", "Loboc, Bohol", "Dumaguete City, Negros Oriental",
            "Siquijor, Siquijor",

            // Eastern Visayas (Region VIII)
            "Tacloban City, Leyte", "Ormoc City, Leyte", "Kalanggaman, Palompon, Leyte",
            "Catbalogan City, Samar", "Calbayog City, Samar", "Borongan City, Eastern Samar",
            "Maasin City, Southern Leyte", "Naval, Biliran",

            // Zamboanga Peninsula (Region IX)
            "Zamboanga City, Zamboanga del Sur", "Pagadian City, Zamboanga del Sur",
            "Dipolog City, Zamboanga del Norte", "Dapitan City, Zamboanga del Norte",

            // Northern Mindanao (Region X)
            "Cagayan de Oro City, Misamis Oriental", "Iligan City, Lanao del Norte",
            "Malaybalay City, Bukidnon", "Valencia City, Bukidnon",
            "Mambajao, Camiguin", "Ozamiz City, Misamis Occidental",

            // Davao Region (Region XI)
            "Davao City, Davao del Sur", "Samal Island, Davao del Norte",
            "Tagum City, Davao del Norte", "Mati City, Davao Oriental",
            "Digos City, Davao del Sur",

            // SOCCSKSARGEN (Region XII)
            "General Santos City, South Cotabato", "Koronadal City, South Cotabato",
            "Lake Sebu, South Cotabato", "Kidapawan City, Cotabato",

            // Caraga (Region XIII)
            "Butuan City, Agusan del Norte", "Surigao City, Surigao del Norte",
            "Siargao, General Luna, Surigao del Norte", "Tandag City, Surigao del Sur",
            "Hinatuan, Surigao del Sur"
        };
    }
}
