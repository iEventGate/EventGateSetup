# US-017: Document Management System - System Location

## Technical Implementation Details

### Frontend Implementation
- **Framework**: Next.js 14 with React 18 and TypeScript
- **Location**: `/src/pages/documents` (shared between company and vendor)
- **Main Components**: `/src/components/documents/`
  - `DocumentLibrary.tsx` - Main document management interface
  - `DocumentUploader.tsx` - Multi-file upload component
  - `DocumentViewer.tsx` - Universal document viewer
  - `DocumentGrid.tsx` - Grid view for documents
  - `DocumentList.tsx` - List view for documents
  - `VersionHistory.tsx` - Version control interface
  - `AccessControl.tsx` - Permission management
  - `ApprovalWorkflow.tsx` - Document approval system
  - `DocumentSearch.tsx` - Advanced search interface
  - `BulkOperations.tsx` - Bulk action management
  - `DocumentProperties.tsx` - Document metadata panel

### File Processing Pipeline
- **Upload Handler**: `/src/services/uploadService.js`
- **File Processing**: `/src/services/fileProcessingService.js`
- **Virus Scanning**: ClamAV integration via `/src/services/antivirusService.js`
- **Preview Generation**: `/src/services/previewService.js`
- **OCR Processing**: Tesseract.js for text extraction
- **Metadata Extraction**: ExifTool and custom parsers

### Backend Services
- **Document API**: `/src/controllers/documentController.js`
- **Storage Service**: `/src/services/storageService.js`
- **Search Service**: `/src/services/documentSearchService.js`
- **Version Control**: `/src/services/versionControlService.js`
- **Access Control**: `/src/services/accessControlService.js`
- **Workflow Engine**: `/src/services/approvalWorkflowService.js`

### Database Schema
```sql
-- Main documents table
CREATE TABLE documents (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    filename VARCHAR(255) NOT NULL,
    original_filename VARCHAR(255) NOT NULL,
    file_path TEXT NOT NULL,
    mime_type VARCHAR(100) NOT NULL,
    file_size BIGINT NOT NULL,
    file_hash VARCHAR(64) NOT NULL UNIQUE,
    owner_id UUID NOT NULL REFERENCES users(id),
    category_id UUID REFERENCES document_categories(id),
    status VARCHAR(50) DEFAULT 'active',
    upload_date TIMESTAMP DEFAULT NOW(),
    last_accessed TIMESTAMP DEFAULT NOW(),
    download_count INTEGER DEFAULT 0,
    metadata JSONB,
    created_at TIMESTAMP DEFAULT NOW(),
    updated_at TIMESTAMP DEFAULT NOW()
);

-- Document versions
CREATE TABLE document_versions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    document_id UUID NOT NULL REFERENCES documents(id),
    version_number VARCHAR(20) NOT NULL,
    file_path TEXT NOT NULL,
    file_size BIGINT NOT NULL,
    file_hash VARCHAR(64) NOT NULL,
    created_by UUID NOT NULL REFERENCES users(id),
    change_notes TEXT,
    created_at TIMESTAMP DEFAULT NOW(),
    UNIQUE(document_id, version_number)
);

-- Document permissions
CREATE TABLE document_permissions (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    document_id UUID NOT NULL REFERENCES documents(id),
    user_id UUID REFERENCES users(id),
    role_id UUID REFERENCES roles(id),
    permission_level VARCHAR(20) NOT NULL,
    granted_by UUID NOT NULL REFERENCES users(id),
    granted_at TIMESTAMP DEFAULT NOW(),
    expires_at TIMESTAMP,
    is_active BOOLEAN DEFAULT true
);

-- Document categories
CREATE TABLE document_categories (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name VARCHAR(100) NOT NULL,
    description TEXT,
    parent_id UUID REFERENCES document_categories(id),
    sort_order INTEGER DEFAULT 0,
    is_active BOOLEAN DEFAULT true
);

-- Document tags
CREATE TABLE document_tags (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    document_id UUID NOT NULL REFERENCES documents(id),
    tag_name VARCHAR(50) NOT NULL,
    created_by UUID NOT NULL REFERENCES users(id),
    created_at TIMESTAMP DEFAULT NOW(),
    UNIQUE(document_id, tag_name)
);

-- Document approval workflow
CREATE TABLE document_approvals (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    document_id UUID NOT NULL REFERENCES documents(id),
    version_id UUID REFERENCES document_versions(id),
    approver_id UUID NOT NULL REFERENCES users(id),
    status VARCHAR(20) DEFAULT 'pending',
    comments TEXT,
    approved_at TIMESTAMP,
    created_at TIMESTAMP DEFAULT NOW()
);

-- Document access logs
CREATE TABLE document_access_logs (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    document_id UUID NOT NULL REFERENCES documents(id),
    user_id UUID NOT NULL REFERENCES users(id),
    action VARCHAR(50) NOT NULL,
    ip_address INET,
    user_agent TEXT,
    accessed_at TIMESTAMP DEFAULT NOW(),
    metadata JSONB
);
```

### File Storage Architecture
- **Primary Storage**: Amazon S3 with intelligent tiering
- **CDN**: CloudFront for global content delivery
- **Backup Storage**: Cross-region replication to secondary S3 bucket
- **Cold Storage**: Amazon Glacier for long-term archival
- **Local Cache**: Redis for frequently accessed file metadata

### API Endpoints
```
# Document Management
GET    /api/v1/documents
POST   /api/v1/documents/upload
GET    /api/v1/documents/:id
PUT    /api/v1/documents/:id
DELETE /api/v1/documents/:id
GET    /api/v1/documents/:id/download

# Version Control
GET    /api/v1/documents/:id/versions
POST   /api/v1/documents/:id/versions
GET    /api/v1/documents/:id/versions/:versionId
POST   /api/v1/documents/:id/versions/:versionId/restore

# Access Control
GET    /api/v1/documents/:id/permissions
POST   /api/v1/documents/:id/permissions
PUT    /api/v1/documents/:id/permissions/:permissionId
DELETE /api/v1/documents/:id/permissions/:permissionId

# Search and Discovery
GET    /api/v1/documents/search
POST   /api/v1/documents/search/advanced
GET    /api/v1/documents/categories
GET    /api/v1/documents/tags

# Approval Workflow
GET    /api/v1/documents/:id/approvals
POST   /api/v1/documents/:id/submit-approval
POST   /api/v1/documents/:id/approve
POST   /api/v1/documents/:id/reject

# Bulk Operations
POST   /api/v1/documents/bulk/download
POST   /api/v1/documents/bulk/delete
POST   /api/v1/documents/bulk/move
POST   /api/v1/documents/bulk/tag
```

### Search Implementation
- **Search Engine**: Elasticsearch with Arabic language support
- **Full-Text Indexing**: OCR text extraction and content indexing
- **Metadata Indexing**: Filename, tags, categories, and custom metadata
- **Real-time Updates**: Near real-time search index updates
- **Search Suggestions**: Auto-complete and search suggestions
- **Faceted Search**: Category, type, and date-based facets

### Security Implementation
- **Authentication**: JWT-based authentication with refresh tokens
- **Authorization**: Role-based access control (RBAC)
- **File Encryption**: AES-256 encryption for stored files
- **Transport Security**: TLS 1.3 for all data transmission
- **API Security**: Rate limiting and request validation
- **Audit Logging**: Comprehensive logging of all document operations

### Performance Optimization
- **Database Indexing**:
  ```sql
  CREATE INDEX idx_documents_owner_status ON documents(owner_id, status);
  CREATE INDEX idx_documents_category_date ON documents(category_id, upload_date);
  CREATE INDEX idx_documents_hash ON documents(file_hash);
  CREATE INDEX idx_permissions_document_user ON document_permissions(document_id, user_id);
  CREATE INDEX idx_access_logs_document_date ON document_access_logs(document_id, accessed_at);
  ```
- **Caching Strategy**:
  - File metadata cached in Redis (30 minutes)
  - Search results cached (10 minutes)
  - Permission checks cached (5 minutes)
  - Document previews cached in CDN (24 hours)

### Real-time Features
- **WebSocket Channels**:
  - `/documents/{documentId}` - Document-specific updates
  - `/documents/approvals` - Approval status changes
  - `/documents/uploads` - Upload progress updates
- **Live Collaboration**: Real-time comments and annotations
- **Status Notifications**: Real-time approval and permission changes

### File Processing Pipeline
```javascript
// Upload processing workflow
const processUpload = async (file) => {
  // 1. Virus scan
  await virusScanner.scan(file);
  
  // 2. File validation
  validateFile(file);
  
  // 3. Generate hash for deduplication
  const hash = generateHash(file);
  
  // 4. Extract metadata
  const metadata = await extractMetadata(file);
  
  // 5. Generate preview
  const preview = await generatePreview(file);
  
  // 6. OCR text extraction
  const extractedText = await extractText(file);
  
  // 7. Store file
  const filePath = await storeFile(file, hash);
  
  // 8. Update search index
  await updateSearchIndex({
    content: extractedText,
    metadata,
    filePath
  });
  
  // 9. Create database record
  return await createDocumentRecord({
    hash,
    metadata,
    filePath,
    extractedText
  });
};
```

### Mobile Implementation
- **Progressive Web App**: Full PWA capabilities with offline support
- **Camera Integration**: Direct document capture from mobile camera
- **Offline Sync**: Queue operations for offline use
- **Push Notifications**: Firebase Cloud Messaging for mobile alerts
- **Touch Optimization**: Touch-friendly interface for mobile devices

### Analytics and Monitoring
- **Usage Analytics**: Document access patterns and popular content
- **Performance Monitoring**: Upload/download speeds and error rates
- **Storage Analytics**: Storage usage trends and optimization opportunities
- **User Behavior**: Document interaction patterns for UX improvements
- **Security Monitoring**: Anomaly detection for suspicious access patterns

### Backup and Disaster Recovery
- **Automated Backups**: Daily encrypted backups to multiple regions
- **Version Backups**: All document versions backed up independently
- **Database Backups**: Point-in-time recovery capabilities
- **Disaster Recovery**: RTO of 4 hours, RPO of 1 hour
- **Cross-region Replication**: Real-time replication to backup region

### Compliance and Legal
- **Data Residency**: Saudi data stored within Saudi Arabia
- **Encryption**: Government-approved encryption standards
- **Audit Compliance**: Complete audit trails for regulatory requirements
- **Privacy Protection**: GDPR-compliant data handling
- **Legal Hold**: Support for litigation hold processes

### Integration Capabilities
- **Office 365**: Direct integration with Microsoft Office suite
- **Google Workspace**: Integration with Google Drive and Docs
- **ERP Systems**: API integration with enterprise resource planning
- **Email Integration**: Document sharing via email integration
- **Third-party Apps**: Webhook and API support for external applications