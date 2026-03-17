# 🏷️ PriceSearcher - Universal Price Comparison Engine

![Node.js](https://img.shields.io/badge/Node.js-18.x-339933?style=for-the-badge&logo=nodedotjs&logoColor=white)
![Express](https://img.shields.io/badge/Express-4.18-000000?style=for-the-badge&logo=express&logoColor=white)
![ScrapingBee](https://img.shields.io/badge/ScrapingBee-API-4CAF50?style=for-the-badge&logo=web&logoColor=white)
![ScraperAPI](https://img.shields.io/badge/ScraperAPI-Proxy-FF6B6B?style=for-the-badge&logo=web&logoColor=white)

A sophisticated Node.js backend service that discovers, extracts, and compares product prices from e-commerce websites across the globe. Features intelligent product matching and multi-language support.

---

## 📋 Table of Contents
- [Overview](#overview)
- [Key Features](#key-features)
- [Videos walkthrough](#Video-walk-through)
- [Technology Stack](#technology-stack)
- [Architecture & Design Patterns](#architecture--design-patterns)
- [API Endpoints](#api-endpoints)
- [Installation & Setup](#installation--setup)
- [Security Features](#security-features)
- [Performance Optimizations](#performance-optimizations)
- [Skills Demonstrated](#skills-demonstrated)
- [Future Enhancements](#future-enhancements)


---

## 🎯 Overview

**PriceSearcher** is a powerful price comparison engine developed by **Dakarayi Gezana** that automatically discovers and extracts product prices from e-commerce websites worldwide. Using intelligent scraping techniques, it provides accurate price comparisons across multiple retailers in any country.

### **Core Capabilities:**
- **🌍 Global Coverage:** Works with any country and any product category including South Africa, Botswana, and Namibia
- **🔍 Smart Extraction:** Uses Groq LLM for intelligent data parsing from web pages
- **🛡️ Anti-Detection:** Employs multiple proxy services to avoid blocking
- **📊 Smart Matching:** Validates product matches with confidence scoring
- **⚡ Batch Processing:** Concurrent URL processing with rate limiting

---

## ✨ Key Features

### **🌐 Universal Country Detection**
- Country code and currency mapping for 195+ countries
- Support for South Africa (ZAR), Botswana (BWP), Namibia (NAD), and more
- Automatic fallback with comprehensive mapping table
- Handles country name variations (e.g., "South Africa", "SA", "ZA", "RSA")

### **🔍 Intelligent Website Discovery**
- Multi-strategy search queries for maximum coverage
- ScrapingBee integration for Google search results
- Country-specific search with localized results
- Duplicate URL elimination with Set data structure
- Smart filtering of non-product pages

### **📄 Data Extraction**
- Groq LLM integration for content parsing
- Multi-language price format recognition
- Handles various currency symbols and formats including South African Rand (R)
- Extracts product names, prices, and currency codes
- Removes noise (scripts, styles, navigation) before analysis

### **🎯 Product Matching**
- Product title validation with confidence scoring
- Fallback text matching for reliability
- Considers variations in naming, model numbers, and specifications
- Multi-language product name matching

### **🛡️ Anti-Blocking Mechanisms**
- Dual proxy service architecture (ScrapingBee + ScraperAPI)
- Configurable timeouts (30 seconds)
- Batch processing with delays to avoid rate limiting

### **⚡ Performance Optimizations**
- Concurrent batch processing (5 URLs per batch)
- Promise.allSettled for fault-tolerant execution
- Request timeout management
- Memory-efficient URL filtering
- Graceful shutdown handling to prevent zombie processes

---
## 📸 Video walk through

### **UI**
(https://github.com/user-attachments/assets/e09c6c2c-6180-4711-9ffc-a19a290d2b40)
*Pre search UI* 


### **Search result dashboard**
(https://github.com/user-attachments/assets/f115e1e8-2e5e-42aa-8d6a-c0562fe4f1b9)
*Results* 

---

## 🛠️ Technology Stack

### **Core Technologies**
| Technology | Version | Purpose |
|-----------|---------|---------|
| **Node.js** | 16.x+ | JavaScript runtime |
| **Express** | 4.18.2 | Web framework |
| **Axios** | 1.6.0 | HTTP client |
| **Cheerio** | 1.0.0-rc.12 | HTML parsing |

### **AI Integration**
| Technology | Version | Purpose |
|-----------|---------|---------|
| **Groq SDK** | 0.26.0 | LLM for data extraction |
| **Llama 3.1 8B** | - | Product information parsing |

### **Scraping Services**
| Service | Purpose | Free Tier |
|--------|---------|-----------|
| **ScrapingBee** | Google search results | 1,000 requests/month |
| **ScraperAPI** | Website content scraping | 5,000 requests/month |

### **Development Tools**
- **Nodemon** - Auto-restart during development
- **dotenv** - Environment variable management
- **ESLint** - Code quality and consistency

---

## 🏗️ Architecture & Design Patterns

### **System Architecture**
```
Client (MVC App) 
    ↓
Express Server (Port 3000) 
    ↓
┌─────────────────────────────────────┐
│       PRICE COMPARISON ENGINE       │
├─────────────────────────────────────┤
│ 1. Country Detection                │
│ 2. Website Discovery (ScrapingBee)  │
│ 3. URL Filtering                    │
│ 4. Data Extraction (ScraperAPI/Groq)│
│ 5. Product Matching                 │
│ 6. Result Aggregation               │
└─────────────────────────────────────┘
    ↓
External Services: ScrapingBee, ScraperAPI, Groq
```

### **Design Patterns Implemented**

#### **1. Orchestration Pattern**
```javascript
async function dynamicComparePrice(query, countryInput) {
  const countryInfo = await getCountryInfo(countryInput);
  const allUrls = await discoverWebsites(query, countryInfo);
  const promisingUrls = allUrls.filter(isLikelyProductPage);
  const products = await processUrls(promisingUrls, countryInfo);
  const validated = await validateProducts(products, query);
  return { products: validated, countryInfo };
}
```

#### **2. Factory Pattern** (Country Info)
Creates appropriate country info objects based on input using fallback mappings.

#### **3. Strategy Pattern** (Search Queries)
Multiple search strategies for comprehensive coverage:
- `buy {query} price {country}`
- `{query} shop {country}`
- `{query} store online {country}`
- `where to buy {query} {country}`
- `{query} {currency} price`

#### **4. Batch Processing Pattern**
Processes URLs in configurable batches with delays to avoid rate limiting.

### **Project Structure**
```
price-searcher/
├── server.js                 # Main application entry point
├── package.json              # Dependencies and scripts
├── .env                      # Environment variables (API keys)
├── .env.example              # Example environment file
├── README.md                 # Project documentation
└── node_modules/             # Dependencies
```

---

## 🔌 API Endpoints

### **Price Comparison**
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/compare-prices` | Compare product prices across multiple websites |

**Request Body:**
```json
{
  "query": "iPhone 15 Pro 256GB",
  "country": "South Africa"
}
```

**Response:**
```json
{
  "success": true,
  "query": "iPhone 15 Pro 256GB",
  "country": {
    "isoCode": "ZA",
    "fullName": "South Africa",
    "currency": "ZAR",
    "isValid": true
  },
  "results": [
    {
      "productName": "Apple iPhone 15 Pro 256GB Natural Titanium",
      "price": 21999.99,
      "currency": "ZAR",
      "originalPriceText": "R 21,999.99",
      "link": "https://www.takealot.com/apple-iphone-15-pro-256gb/PLID123456",
      "website": "takealot.com",
      "matchConfidence": 98,
      "matchReason": "Exact product match with correct specifications"
    },
    {
      "productName": "iPhone 15 Pro 256GB - Deep Purple",
      "price": 22499.00,
      "currency": "ZAR",
      "originalPriceText": "R 22,499.00",
      "link": "https://www.istore.co.za/iphone-15-pro-256gb",
      "website": "istore.co.za",
      "matchConfidence": 95,
      "matchReason": "Product match with color variation"
    }
  ],
  "totalFound": 2,
  "searchStrategies": [
    "buy iPhone 15 Pro 256GB price South Africa",
    "iPhone 15 Pro 256GB shop South Africa",
    "iPhone 15 Pro 256GB store online South Africa",
    "where to buy iPhone 15 Pro 256GB South Africa",
    "iPhone 15 Pro 256GB ZAR price"
  ],
  "timestamp": "2025-03-16T15:30:45.123Z"
}
```

### **Health Check**
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/health` | Check API status and service availability |

**Response:**
```json
{
  "status": "healthy",
  "timestamp": "2025-03-16T15:30:45.123Z",
  "services": {
    "groq": true,
    "scrapingbee": true,
    "scraperapi": true
  }
}
```

---

## 🚀 Installation & Setup

### **Prerequisites**
- Node.js 16.x or higher
- npm 8.x or higher
- API keys for Groq, ScrapingBee, and ScraperAPI

### **Step 1: Clone Repository**
```bash
git clone https://github.com/DakarayiG/PriceSearcher.git
cd price-searcher
```

### **Step 2: Install Dependencies**
```bash
npm install
```

### **Step 3: Configure Environment Variables**
Create a `.env` file in the root directory:
```env
# Server Configuration
PORT=3000

# Groq API Key (Get from https://console.groq.com)
GROQ_API_KEY=your_groq_api_key_here

# ScrapingBee API Key (Get from https://www.scrapingbee.com)
SCRAPINGBEE_API_KEY=your_scrapingbee_api_key_here

# ScraperAPI Key (Get from https://www.scraperapi.com)
SCRAPERAPI_API_KEY=your_scraperapi_api_key_here
```

### **Step 4: Start the Server**
```bash
# Production mode
npm start

# Development mode (with auto-reload)
npm run dev
```

### **Step 5: Test the API**
```bash
# Health check
curl http://localhost:3000/health

# Price comparison for South Africa
curl -X POST http://localhost:3000/api/compare-prices \
  -H "Content-Type: application/json" \
  -d '{"query":"iPhone 15","country":"South Africa"}'

# Price comparison for Botswana
curl -X POST http://localhost:3000/api/compare-prices \
  -H "Content-Type: application/json" \
  -d '{"query":"iPhone 15","country":"Botswana"}'

# Price comparison for Namibia
curl -X POST http://localhost:3000/api/compare-prices \
  -H "Content-Type: application/json" \
  -d '{"query":"iPhone 15","country":"Namibia"}'
```

---

## 🔒 Security Features

### **Process Management**
- ✅ Zombie process prevention with graceful shutdown
- ✅ Windows-specific SIGINT handling
- ✅ Timeout-based force termination (5 seconds)
- ✅ Multiple signal handlers (SIGINT, SIGTERM)

### **API Key Protection**
- ✅ Environment variable storage (never hardcoded)
- ✅ Startup validation (exits if keys missing)
- ✅ Individual service status in health check

### **Error Handling**
- ✅ Uncaught exception handlers
- ✅ Unhandled promise rejection handlers
- ✅ Graceful degradation with fallbacks
- ✅ Detailed error logging without exposing secrets

### **Request Security**
- ✅ CORS enabled for controlled access
- ✅ JSON body parsing with size limits
- ✅ Request timeout management (30 seconds)
- ✅ Input validation for required parameters

---

## ⚡ Performance Optimizations

### **Concurrency Management**
- ✅ Batch processing with configurable size (default: 5)
- ✅ Promise.allSettled for fault tolerance
- ✅ Delays between batches (800ms) to avoid rate limiting
- ✅ Parallel URL processing within batches

### **Memory Optimization**
- ✅ Stream-based HTML parsing with Cheerio
- ✅ Text truncation (15,000 chars) for processing
- ✅ Set data structure for URL deduplication
- ✅ Efficient DOM manipulation with Cheerio

### **Network Optimization**
- ✅ Connection pooling with Axios
- ✅ Configurable timeouts (30 seconds)
- ✅ Keep-alive connections for reuse

---

## 💼 Skills Demonstrated

### **Backend Development:**
- ✅ Node.js/Express server architecture
- ✅ RESTful API design principles
- ✅ Asynchronous programming (async/await, Promises)
- ✅ Error handling and recovery strategies
- ✅ Process management and signal handling
- ✅ Environment-based configuration

### **Web Scraping & Automation:**
- ✅ Proxy service integration (ScrapingBee, ScraperAPI)
- ✅ HTML parsing with Cheerio
- ✅ Anti-blocking strategies
- ✅ Rate limiting and batch processing
- ✅ Country-specific search localization

### **API Integration:**
- ✅ Third-party API integration (Groq for data extraction)
- ✅ Response parsing and validation
- ✅ Error handling for external services
- ✅ Rate limit management

### **Software Engineering:**
- ✅ Modular function design
- ✅ Separation of concerns
- ✅ Error-first development
- ✅ Comprehensive logging
- ✅ Configuration management

### **African Market Focus:**
- ✅ Support for South African retailers (Takealot, iStore, Incredible Connection)
- ✅ Botswana market readiness (BWP currency)
- ✅ Namibia market readiness (NAD currency)
- ✅ Regional price comparison capabilities

---

## 🔮 Future Enhancements

### **Phase 1: Core Improvements**
- [ ] Redis caching layer for repeated queries
- [ ] More sophisticated URL filtering
- [ ] Enhanced error recovery mechanisms
- [ ] Request queuing system

### **Phase 2: African Market Expansion**
- [ ] Zimbabwean retailers and ZWL support
- [ ] Zambian market integration
- [ ] Mozambican retailer support
- [ ] Cross-border price comparisons within SADC
- [ ] Local currency formatting for all African countries

### **Phase 3: Advanced Features**
- [ ] Price history tracking and trends
- [ ] Email alerts for price drops
- [ ] Multi-product comparison
- [ ] Export results (CSV, PDF)
- [ ] Mobile app integration

---

## 📊 Project Metrics

- **Lines of Code:** ~1,500+
- **Development Time:** 2-3 weeks
- **API Endpoints:** 2 (expandable)
- **External Services:** 3
- **Countries Supported:** 195+ (including South Africa, Botswana, Namibia, Zimbabwe)
- **Average Response Time:** 30-60 seconds

---

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

---



## 👨‍💻 Author

**Dakarayi Gezana**
- GitHub: [@DakarayiG](https://github.com/DakarayiG)
- LinkedIn: [Dakarayi Gezana](https://www.linkedin.com/in/dakarayi-gezana-18a450318)
- Email: gezanadakarayi@gmail.com

---

## 🙏 Acknowledgments

- Groq for the LLM API
- ScrapingBee for reliable search scraping
- ScraperAPI for website content access
- Node.js community for excellent libraries

---

## 📞 Support

For support, email gezanadakarayi@gmail.com or open an issue in the GitHub repository.

---

<div align="center">

**⭐ Star this repository if you found it helpful!**

Built with Node.js and Express by **Dakarayi Gezana**

</div>
