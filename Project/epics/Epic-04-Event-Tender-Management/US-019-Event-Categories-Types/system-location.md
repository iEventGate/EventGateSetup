# US-019: Event Categories & Types - System Location

## Technical Implementation Details

### Frontend Implementation
- **Framework**: Next.js 14 with React 18 and TypeScript
- **Location**: `/src/pages/admin/categories` and `/src/pages/company/events/categories`
- **Core Components**: `/src/components/categories/`
  - `CategoryTree.tsx` - Hierarchical category tree component
  - `CategoryManager.tsx` - Category management interface
  - `CategorySelector.tsx` - Category selection for events
  - `TemplateBuilder.tsx` - Event template creation tool
  - `CategoryAnalytics.tsx` - Category performance analytics
  - `SmartCategorization.tsx` - AI-powered category suggestions
  - `CategoryConfiguration.tsx` - Category settings and rules
  - `MultiCategorySelector.tsx` - Multiple category selection
  - `VendorCategoryMatcher.tsx` - Vendor category expertise matching

### Backend Services
- **API Controller**: `/src/controllers/admin/categoryController.js`
- **Service Layer**: `/src/services/categoryService.js`
- **Template Service**: `/src/services/templateService.js`
- **Analytics Service**: `/src/services/categoryAnalyticsService.js`
- **AI Service**: `/src/services/categorySuggestionService.js`
- **Matching Service**: `/src/services/vendorCategoryMatchingService.js`

### Database Schema
```sql
-- Main categories table
CREATE TABLE event_categories (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    parent_id UUID REFERENCES event_categories(id),
    name_en VARCHAR(100) NOT NULL,
    name_ar VARCHAR(100) NOT NULL,
    description_en TEXT,
    description_ar TEXT,
    icon VARCHAR(50),
    color VARCHAR(7),
    hierarchy_level INTEGER NOT NULL,
    sort_order INTEGER NOT NULL,
    is_active BOOLEAN DEFAULT true,
    requires_approval BOOLEAN DEFAULT false,
    min_budget_range DECIMAL(15,2),
    max_budget_range DECIMAL(15,2),
    created_by UUID NOT NULL REFERENCES users(id),
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Category hierarchy path for efficient queries
CREATE TABLE category_hierarchy (
    ancestor_id UUID NOT NULL REFERENCES event_categories(id),
    descendant_id UUID NOT NULL REFERENCES event_categories(id),
    path_length INTEGER NOT NULL,
    PRIMARY KEY (ancestor_id, descendant_id)
);

-- Event templates for categories
CREATE TABLE event_templates (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    category_id UUID NOT NULL REFERENCES event_categories(id),
    name VARCHAR(150) NOT NULL,
    description TEXT,
    template_data JSONB NOT NULL,
    field_configuration JSONB NOT NULL,
    validation_rules JSONB,
    estimated_duration INTEGER, -- in days
    typical_budget_min DECIMAL(15,2),
    typical_budget_max DECIMAL(15,2),
    required_skills JSONB,
    is_active BOOLEAN DEFAULT true,
    version VARCHAR(10) NOT NULL DEFAULT '1.0',
    created_by UUID NOT NULL REFERENCES users(id),
    created_at TIMESTAMP DEFAULT NOW(),
    usage_count INTEGER DEFAULT 0
);

-- Category-specific field definitions
CREATE TABLE category_fields (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    category_id UUID NOT NULL REFERENCES event_categories(id),
    field_name VARCHAR(100) NOT NULL,
    field_type VARCHAR(50) NOT NULL, -- text, number, date, select, file
    is_required BOOLEAN DEFAULT false,
    validation_rules JSONB,
    field_options JSONB, -- for select fields
    help_text TEXT,
    display_order INTEGER NOT NULL,
    is_active BOOLEAN DEFAULT true
);

-- Vendor category expertise
CREATE TABLE vendor_category_expertise (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    vendor_id UUID NOT NULL REFERENCES vendors(id),
    category_id UUID NOT NULL REFERENCES event_categories(id),
    expertise_level VARCHAR(20) NOT NULL, -- beginner, intermediate, expert
    years_experience INTEGER NOT NULL,
    certification_documents JSONB,
    portfolio_items JSONB,
    success_rate DECIMAL(5,2),
    average_rating DECIMAL(3,2),
    total_projects INTEGER DEFAULT 0,
    verified_at TIMESTAMP,
    verified_by UUID REFERENCES users(id)
);

-- Category performance analytics
CREATE TABLE category_analytics (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    category_id UUID NOT NULL REFERENCES event_categories(id),
    period_start DATE NOT NULL,
    period_end DATE NOT NULL,
    event_count INTEGER DEFAULT 0,
    vendor_count INTEGER DEFAULT 0,
    total_budget DECIMAL(15,2) DEFAULT 0,
    average_budget DECIMAL(15,2),
    success_rate DECIMAL(5,2),
    average_completion_time INTEGER, -- in days
    vendor_satisfaction DECIMAL(3,2),
    company_satisfaction DECIMAL(3,2),
    created_at TIMESTAMP DEFAULT NOW()
);

-- Event-category associations (for multi-category events)
CREATE TABLE event_categories_mapping (
    event_id UUID NOT NULL REFERENCES events(id),
    category_id UUID NOT NULL REFERENCES event_categories(id),
    is_primary BOOLEAN DEFAULT false,
    budget_allocation DECIMAL(5,2), -- percentage
    specific_requirements TEXT,
    PRIMARY KEY (event_id, category_id)
);
```

### AI-Powered Category Suggestion Service
```python
# Category suggestion using NLP
class CategorySuggestionService:
    def __init__(self):
        self.nlp_model = load('en_core_web_sm')
        self.category_embeddings = self.load_category_embeddings()
        self.classifier = self.load_trained_classifier()
    
    def suggest_categories(self, event_description, event_requirements):
        # Process text
        doc = self.nlp_model(event_description + " " + event_requirements)
        
        # Extract features
        features = self.extract_features(doc)
        
        # Get predictions
        predictions = self.classifier.predict_proba([features])[0]
        
        # Rank categories by confidence
        category_scores = list(zip(self.category_names, predictions))
        category_scores.sort(key=lambda x: x[1], reverse=True)
        
        return [{
            'category_id': self.category_mapping[name],
            'category_name': name,
            'confidence': score,
            'reasoning': self.explain_prediction(name, features)
        } for name, score in category_scores[:5] if score > 0.3]
```

### API Endpoints
```
# Category Management
GET    /api/v1/categories
POST   /api/v1/categories
PUT    /api/v1/categories/:categoryId
DELETE /api/v1/categories/:categoryId
GET    /api/v1/categories/hierarchy
POST   /api/v1/categories/:categoryId/move

# Category Templates
GET    /api/v1/categories/:categoryId/templates
POST   /api/v1/categories/:categoryId/templates
PUT    /api/v1/templates/:templateId
DELETE /api/v1/templates/:templateId
GET    /api/v1/templates/:templateId/usage-stats

# Category Fields
GET    /api/v1/categories/:categoryId/fields
POST   /api/v1/categories/:categoryId/fields
PUT    /api/v1/category-fields/:fieldId
DELETE /api/v1/category-fields/:fieldId

# Category Suggestions
POST   /api/v1/categories/suggest
POST   /api/v1/categories/validate-selection
GET    /api/v1/categories/popular
GET    /api/v1/categories/trending

# Vendor Category Expertise
GET    /api/v1/vendors/:vendorId/categories
POST   /api/v1/vendors/:vendorId/categories
PUT    /api/v1/vendors/:vendorId/categories/:categoryId
DELETE /api/v1/vendors/:vendorId/categories/:categoryId

# Category Analytics
GET    /api/v1/categories/:categoryId/analytics
GET    /api/v1/categories/performance-report
GET    /api/v1/categories/market-trends
POST   /api/v1/categories/analytics/export
```

### Category Tree Management
```typescript
// Efficient category tree operations
class CategoryTreeManager {
  private categoryMap: Map<string, Category> = new Map();
  private hierarchyMap: Map<string, string[]> = new Map();
  
  constructor(categories: Category[]) {
    this.buildCategoryMaps(categories);
  }
  
  getSubcategories(categoryId: string): Category[] {
    const subcategoryIds = this.hierarchyMap.get(categoryId) || [];
    return subcategoryIds.map(id => this.categoryMap.get(id)).filter(Boolean);
  }
  
  getCategoryPath(categoryId: string): Category[] {
    const path: Category[] = [];
    let currentCategory = this.categoryMap.get(categoryId);
    
    while (currentCategory) {
      path.unshift(currentCategory);
      currentCategory = currentCategory.parent_id 
        ? this.categoryMap.get(currentCategory.parent_id) 
        : null;
    }
    
    return path;
  }
  
  moveCategory(categoryId: string, newParentId: string): boolean {
    // Validate move operation
    if (this.wouldCreateCircularReference(categoryId, newParentId)) {
      return false;
    }
    
    // Update category hierarchy
    const category = this.categoryMap.get(categoryId);
    if (category) {
      category.parent_id = newParentId;
      this.rebuildHierarchy();
      return true;
    }
    
    return false;
  }
}
```

### Template Engine
```javascript
// Dynamic template processing
class EventTemplateEngine {
  async applyTemplate(templateId, eventData) {
    const template = await this.getTemplate(templateId);
    const processedTemplate = this.processTemplate(template, eventData);
    
    return {
      fields: processedTemplate.fields,
      validationRules: processedTemplate.validation_rules,
      defaultValues: processedTemplate.default_values,
      conditionalLogic: processedTemplate.conditional_logic
    };
  }
  
  processTemplate(template, eventData) {
    // Process template with event context
    const processor = new TemplateProcessor();
    
    return {
      fields: processor.processFields(template.field_configuration, eventData),
      validation_rules: processor.processValidation(template.validation_rules),
      default_values: processor.calculateDefaults(template.template_data, eventData),
      conditional_logic: processor.processConditionals(template.conditional_logic)
    };
  }
  
  validateTemplate(template) {
    const validator = new TemplateValidator();
    
    return {
      isValid: validator.validate(template),
      errors: validator.getErrors(),
      warnings: validator.getWarnings()
    };
  }
}
```

### Vendor-Category Matching Algorithm
```javascript
// Advanced vendor-category matching
class VendorCategoryMatcher {
  async findQualifiedVendors(categoryIds, eventRequirements) {
    const vendors = await this.getVendorsByCategories(categoryIds);
    
    return vendors.map(vendor => ({
      vendor_id: vendor.id,
      match_score: this.calculateMatchScore(vendor, categoryIds, eventRequirements),
      category_expertise: this.getVendorCategoryExpertise(vendor, categoryIds),
      availability: this.checkVendorAvailability(vendor),
      recommendations: this.getRecommendations(vendor, categoryIds)
    })).sort((a, b) => b.match_score - a.match_score);
  }
  
  calculateMatchScore(vendor, categoryIds, requirements) {
    let score = 0;
    
    // Category expertise score (40%)
    score += this.calculateExpertiseScore(vendor, categoryIds) * 0.4;
    
    // Experience score (25%)
    score += this.calculateExperienceScore(vendor, categoryIds) * 0.25;
    
    // Performance score (20%)
    score += this.calculatePerformanceScore(vendor, categoryIds) * 0.2;
    
    // Availability score (15%)
    score += this.calculateAvailabilityScore(vendor) * 0.15;
    
    return Math.min(score, 100);
  }
}
```

### Caching Strategy
```javascript
// Multi-level caching for categories
const categoryCache = {
  // Level 1: In-memory cache for hot data
  l1: new Map(),
  
  // Level 2: Redis cache for warm data
  l2: redis,
  
  // Level 3: Database for cold data
  l3: database,
  
  async getCategory(categoryId) {
    // Try L1 cache first
    if (this.l1.has(categoryId)) {
      return this.l1.get(categoryId);
    }
    
    // Try L2 cache
    const cached = await this.l2.get(`category:${categoryId}`);
    if (cached) {
      const category = JSON.parse(cached);
      this.l1.set(categoryId, category);
      return category;
    }
    
    // Fetch from database
    const category = await this.l3.getCategory(categoryId);
    if (category) {
      this.l1.set(categoryId, category);
      await this.l2.setex(`category:${categoryId}`, 3600, JSON.stringify(category));
    }
    
    return category;
  },
  
  invalidate(categoryId) {
    this.l1.delete(categoryId);
    this.l2.del(`category:${categoryId}`);
  }
};
```

### Analytics and Reporting
- **Real-time Analytics**: Real-time category usage and performance metrics
- **Trend Analysis**: Machine learning-based trend prediction
- **Performance Monitoring**: Category-specific KPI tracking
- **Market Intelligence**: Competitive category analysis
- **Optimization Suggestions**: AI-powered category optimization recommendations

### Security and Access Control
- **Role-Based Access**: Granular permissions for category management
- **Data Encryption**: Encrypt sensitive category configuration data
- **Audit Trail**: Complete audit log for category changes
- **API Security**: Secure API endpoints with authentication and rate limiting
- **Data Validation**: Comprehensive input validation and sanitization