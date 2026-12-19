# ERD data dictionary

This dictionary is generated from `db/install.sql`, the MariaDB translation of the client's ERD. The application uses these tables in the single `db_hrms` database. The SQL file and EF migration are the schema authority.

## `properties`

| Column | MariaDB definition |
| --- | --- |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `code` | `varchar(20) NOT NULL` |
| `name` | `varchar(150) NOT NULL` |
| `timezone` | `varchar(64) NOT NULL` |
| `currency_code` | `char(3) NOT NULL` |
| `tax_reg_no` | `varchar(60) NULL` |
| `is_active` | `tinyint(1) NOT NULL DEFAULT 1` |
| `created_at` | `datetime(6) NOT NULL` |

## `roles`

| Column | MariaDB definition |
| --- | --- |
| `role_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `code` | `varchar(40) NOT NULL` |
| `name` | `varchar(100) NOT NULL` |
| `scope` | `varchar(20) NOT NULL` |

## `permissions`

| Column | MariaDB definition |
| --- | --- |
| `permission_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `code` | `varchar(80) NOT NULL` |
| `description` | `varchar(255) NULL` |

## `role_permissions`

| Column | MariaDB definition |
| --- | --- |
| `role_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `permission_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |

## `staff_users`

| Column | MariaDB definition |
| --- | --- |
| `staff_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `username` | `varchar(80) NOT NULL` |
| `email` | `varchar(160) NOT NULL` |
| `password_hash` | `varchar(255) NOT NULL` |
| `full_name` | `varchar(150) NOT NULL` |
| `status` | `varchar(20) NOT NULL DEFAULT 'ACTIVE'` |
| `last_login_at` | `datetime(6) NULL` |
| `created_at` | `datetime(6) NOT NULL` |

## `staff_roles`

| Column | MariaDB definition |
| --- | --- |
| `staff_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `role_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `assigned_at` | `datetime(6) NOT NULL` |

## `audit_logs`

| Column | MariaDB definition |
| --- | --- |
| `audit_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `actor_staff_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `system_source` | `varchar(10) NOT NULL` |
| `entity_name` | `varchar(80) NOT NULL` |
| `entity_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `action` | `varchar(40) NOT NULL` |
| `before_json` | `json NULL` |
| `after_json` | `json NULL` |
| `ip_address` | `varchar(45) NULL` |
| `occurred_at` | `datetime(6) NOT NULL` |

## `loyalty_tiers`

| Column | MariaDB definition |
| --- | --- |
| `loyalty_tier_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `code` | `varchar(30) NOT NULL` |
| `name` | `varchar(80) NOT NULL` |
| `rank_order` | `int NOT NULL` |
| `points_multiplier` | `decimal(5,2) NOT NULL DEFAULT 1.00` |

## `guests`

| Column | MariaDB definition |
| --- | --- |
| `guest_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `loyalty_tier_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `first_name` | `varchar(100) NOT NULL` |
| `last_name` | `varchar(100) NOT NULL` |
| `email` | `varchar(160) NULL` |
| `phone` | `varchar(40) NULL` |
| `vip_flag` | `tinyint(1) NOT NULL DEFAULT 0` |
| `loyalty_points` | `int NOT NULL DEFAULT 0` |
| `created_at` | `datetime(6) NOT NULL` |

## `guest_preferences`

| Column | MariaDB definition |
| --- | --- |
| `preference_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `guest_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `category` | `varchar(40) NOT NULL` |
| `pref_key` | `varchar(80) NOT NULL` |
| `pref_value` | `varchar(255) NOT NULL` |

## `communication_logs`

| Column | MariaDB definition |
| --- | --- |
| `comm_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `guest_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `reservation_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `channel` | `varchar(20) NOT NULL` |
| `template_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `recipient` | `varchar(160) NOT NULL` |
| `subject` | `varchar(255) NULL` |
| `status` | `varchar(20) NOT NULL` |
| `sent_at` | `datetime(6) NULL` |

## `support_tickets`

| Column | MariaDB definition |
| --- | --- |
| `ticket_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `guest_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `reporter_staff_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `assignee_staff_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `reservation_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `pos_order_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `category` | `varchar(40) NOT NULL` |
| `priority` | `varchar(15) NOT NULL` |
| `status` | `varchar(20) NOT NULL` |
| `subject` | `varchar(200) NOT NULL` |
| `created_at` | `datetime(6) NOT NULL` |
| `resolved_at` | `datetime(6) NULL` |

## `document_templates`

| Column | MariaDB definition |
| --- | --- |
| `template_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `doc_type` | `varchar(30) NOT NULL` |
| `code` | `varchar(60) NOT NULL` |
| `version` | `int NOT NULL DEFAULT 1` |
| `body_template` | `text NOT NULL` |
| `is_active` | `tinyint(1) NOT NULL DEFAULT 1` |

## `generated_documents`

| Column | MariaDB definition |
| --- | --- |
| `document_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `template_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `folio_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `payment_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `reservation_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `doc_number` | `varchar(80) NOT NULL` |
| `storage_uri` | `varchar(500) NOT NULL` |
| `issued_at` | `datetime(6) NOT NULL` |

## `room_types`

| Column | MariaDB definition |
| --- | --- |
| `room_type_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `code` | `varchar(30) NOT NULL` |
| `name` | `varchar(120) NOT NULL` |
| `base_occupancy` | `int NOT NULL` |
| `max_occupancy` | `int NOT NULL` |
| `base_rate` | `decimal(12,2) NOT NULL` |

## `rooms`

| Column | MariaDB definition |
| --- | --- |
| `room_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `room_type_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `room_number` | `varchar(20) NOT NULL` |
| `floor_number` | `int NULL` |
| `housekeeping_status` | `varchar(20) NOT NULL` |
| `occupancy_status` | `varchar(20) NOT NULL` |
| `is_active` | `tinyint(1) NOT NULL DEFAULT 1` |

## `room_status_history`

| Column | MariaDB definition |
| --- | --- |
| `room_status_history_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `room_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `changed_by_staff_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `housekeeping_status` | `varchar(20) NOT NULL` |
| `occupancy_status` | `varchar(20) NOT NULL` |
| `reason` | `varchar(255) NULL` |
| `changed_at` | `datetime(6) NOT NULL` |

## `rate_periods`

| Column | MariaDB definition |
| --- | --- |
| `rate_period_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `name` | `varchar(100) NOT NULL` |
| `start_date` | `date NOT NULL` |
| `end_date` | `date NOT NULL` |
| `season_type` | `varchar(20) NOT NULL` |

## `dynamic_pricing_rules`

| Column | MariaDB definition |
| --- | --- |
| `pricing_rule_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `room_type_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `rate_period_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `occupancy_threshold_pct` | `decimal(5,2) NULL` |
| `adjustment_type` | `varchar(15) NOT NULL` |
| `adjustment_value` | `decimal(10,2) NOT NULL` |
| `priority` | `int NOT NULL DEFAULT 100` |
| `is_active` | `tinyint(1) NOT NULL DEFAULT 1` |

## `promotions`

| Column | MariaDB definition |
| --- | --- |
| `promotion_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `promo_code` | `varchar(40) NOT NULL` |
| `discount_type` | `varchar(15) NOT NULL` |
| `discount_value` | `decimal(10,2) NOT NULL` |
| `valid_from` | `date NOT NULL` |
| `valid_to` | `date NOT NULL` |

## `booking_restrictions`

| Column | MariaDB definition |
| --- | --- |
| `restriction_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `room_type_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `rate_period_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `target_date` | `date NOT NULL` |
| `min_los` | `int NULL` |
| `max_los` | `int NULL` |
| `closed_to_arrival` | `tinyint(1) NOT NULL DEFAULT 0` |
| `closed_to_departure` | `tinyint(1) NOT NULL DEFAULT 0` |
| `stop_sell` | `tinyint(1) NOT NULL DEFAULT 0` |

## `booking_channels`

| Column | MariaDB definition |
| --- | --- |
| `channel_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `code` | `varchar(30) NOT NULL` |
| `name` | `varchar(100) NOT NULL` |
| `channel_type` | `varchar(20) NOT NULL` |
| `commission_pct` | `decimal(5,2) NOT NULL DEFAULT 0.00` |

## `group_bookings`

| Column | MariaDB definition |
| --- | --- |
| `group_booking_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `group_name` | `varchar(160) NOT NULL` |
| `contact_guest_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `master_folio_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `arrival_date` | `date NOT NULL` |
| `departure_date` | `date NOT NULL` |
| `status` | `varchar(20) NOT NULL` |

## `reservations`

| Column | MariaDB definition |
| --- | --- |
| `reservation_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `channel_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `group_booking_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `primary_guest_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `promotion_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `confirmation_code` | `varchar(40) NOT NULL` |
| `check_in_date` | `date NOT NULL` |
| `check_out_date` | `date NOT NULL` |
| `adults` | `int NOT NULL DEFAULT 1` |
| `children` | `int NOT NULL DEFAULT 0` |
| `status` | `varchar(20) NOT NULL` |
| `created_at` | `datetime(6) NOT NULL` |

## `reservation_rooms`

| Column | MariaDB definition |
| --- | --- |
| `reservation_room_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `reservation_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `room_type_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `room_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `nightly_rate` | `decimal(12,2) NOT NULL` |
| `actual_check_in_at` | `datetime(6) NULL` |
| `actual_check_out_at` | `datetime(6) NULL` |

## `reservation_guests`

| Column | MariaDB definition |
| --- | --- |
| `reservation_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `guest_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `is_primary` | `tinyint(1) NOT NULL DEFAULT 0` |

## `extra_charges_catalog`

| Column | MariaDB definition |
| --- | --- |
| `extra_charge_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `code` | `varchar(30) NOT NULL` |
| `name` | `varchar(120) NOT NULL` |
| `unit_price` | `decimal(12,2) NOT NULL` |
| `charge_category` | `varchar(30) NOT NULL` |

## `reservation_extra_charges`

| Column | MariaDB definition |
| --- | --- |
| `res_extra_charge_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `reservation_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `extra_charge_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `quantity` | `int NOT NULL DEFAULT 1` |
| `unit_price` | `decimal(12,2) NOT NULL` |

## `housekeeping_tasks`

| Column | MariaDB definition |
| --- | --- |
| `task_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `room_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `reservation_room_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `assigned_staff_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `task_type` | `varchar(20) NOT NULL` |
| `status` | `varchar(20) NOT NULL` |
| `scheduled_for` | `date NOT NULL` |
| `completed_at` | `datetime(6) NULL` |

## `parking_spaces`

| Column | MariaDB definition |
| --- | --- |
| `parking_space_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `zone_code` | `varchar(20) NOT NULL` |
| `space_number` | `varchar(20) NOT NULL` |
| `space_type` | `varchar(20) NOT NULL` |
| `hourly_rate` | `decimal(10,2) NOT NULL DEFAULT 0.00` |

## `parking_passes`

| Column | MariaDB definition |
| --- | --- |
| `parking_pass_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `parking_space_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `reservation_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `guest_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `vehicle_plate` | `varchar(25) NOT NULL` |
| `pass_type` | `varchar(20) NOT NULL` |
| `valid_from` | `datetime(6) NOT NULL` |
| `valid_to` | `datetime(6) NOT NULL` |
| `status` | `varchar(20) NOT NULL` |

## `spa_services`

| Column | MariaDB definition |
| --- | --- |
| `spa_service_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `code` | `varchar(30) NOT NULL` |
| `name` | `varchar(140) NOT NULL` |
| `duration_min` | `int NOT NULL` |
| `base_price` | `decimal(12,2) NOT NULL` |

## `therapists`

| Column | MariaDB definition |
| --- | --- |
| `therapist_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `staff_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `license_no` | `varchar(60) NULL` |
| `specialty` | `varchar(120) NULL` |
| `is_active` | `tinyint(1) NOT NULL DEFAULT 1` |

## `spa_bookings`

| Column | MariaDB definition |
| --- | --- |
| `spa_booking_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `spa_service_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `therapist_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `guest_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `reservation_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `start_at` | `datetime(6) NOT NULL` |
| `end_at` | `datetime(6) NOT NULL` |
| `status` | `varchar(20) NOT NULL` |
| `quoted_price` | `decimal(12,2) NOT NULL` |

## `dining_areas`

| Column | MariaDB definition |
| --- | --- |
| `dining_area_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `name` | `varchar(100) NOT NULL` |
| `area_type` | `varchar(20) NOT NULL` |

## `dining_tables`

| Column | MariaDB definition |
| --- | --- |
| `dining_table_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `dining_area_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `table_code` | `varchar(20) NOT NULL` |
| `seat_capacity` | `int NOT NULL` |
| `status` | `varchar(20) NOT NULL` |

## `menu_categories`

| Column | MariaDB definition |
| --- | --- |
| `menu_category_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `parent_category_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `name` | `varchar(100) NOT NULL` |
| `sort_order` | `int NOT NULL DEFAULT 0` |

## `menu_items`

| Column | MariaDB definition |
| --- | --- |
| `menu_item_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `menu_category_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `sku` | `varchar(40) NOT NULL` |
| `name` | `varchar(150) NOT NULL` |
| `price` | `decimal(12,2) NOT NULL` |
| `is_active` | `tinyint(1) NOT NULL DEFAULT 1` |

## `menu_modifiers`

| Column | MariaDB definition |
| --- | --- |
| `modifier_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `name` | `varchar(100) NOT NULL` |
| `price_delta` | `decimal(12,2) NOT NULL DEFAULT 0.00` |

## `menu_item_modifiers`

| Column | MariaDB definition |
| --- | --- |
| `menu_item_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `modifier_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `is_required` | `tinyint(1) NOT NULL DEFAULT 0` |

## `suppliers`

| Column | MariaDB definition |
| --- | --- |
| `supplier_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `name` | `varchar(160) NOT NULL` |
| `contact_email` | `varchar(160) NULL` |
| `payment_terms` | `varchar(60) NULL` |
| `is_active` | `tinyint(1) NOT NULL DEFAULT 1` |

## `inventory_items`

| Column | MariaDB definition |
| --- | --- |
| `inventory_item_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `sku` | `varchar(50) NOT NULL` |
| `name` | `varchar(160) NOT NULL` |
| `uom` | `varchar(20) NOT NULL` |
| `reorder_level` | `decimal(12,3) NOT NULL DEFAULT 0` |
| `current_qty` | `decimal(12,3) NOT NULL DEFAULT 0` |

## `recipe_bom`

| Column | MariaDB definition |
| --- | --- |
| `bom_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `menu_item_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `inventory_item_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `qty_required` | `decimal(12,4) NOT NULL` |
| `waste_factor_pct` | `decimal(5,2) NOT NULL DEFAULT 0.00` |

## `purchase_orders`

| Column | MariaDB definition |
| --- | --- |
| `po_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `supplier_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `po_number` | `varchar(50) NOT NULL` |
| `status` | `varchar(20) NOT NULL` |
| `ordered_at` | `datetime(6) NOT NULL` |

## `purchase_order_lines`

| Column | MariaDB definition |
| --- | --- |
| `po_line_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `po_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `inventory_item_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `ordered_qty` | `decimal(12,3) NOT NULL` |
| `unit_cost` | `decimal(12,4) NOT NULL` |

## `receiving_records`

| Column | MariaDB definition |
| --- | --- |
| `receiving_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `po_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `received_by_staff_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `receipt_number` | `varchar(50) NOT NULL` |
| `received_at` | `datetime(6) NOT NULL` |

## `stock_movements`

| Column | MariaDB definition |
| --- | --- |
| `movement_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `inventory_item_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `receiving_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `pos_order_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `actor_staff_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `movement_type` | `varchar(20) NOT NULL` |
| `qty_delta` | `decimal(12,3) NOT NULL` |
| `reason` | `varchar(255) NULL` |
| `occurred_at` | `datetime(6) NOT NULL` |

## `pos_orders`

| Column | MariaDB definition |
| --- | --- |
| `pos_order_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `order_type` | `varchar(20) NOT NULL` |
| `status` | `varchar(20) NOT NULL` |
| `guest_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `reservation_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `server_staff_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `opened_at` | `datetime(6) NOT NULL` |
| `closed_at` | `datetime(6) NULL` |

## `pos_order_table_assignments`

| Column | MariaDB definition |
| --- | --- |
| `pos_order_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `dining_table_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `assigned_at` | `datetime(6) NOT NULL` |

## `pos_order_items`

| Column | MariaDB definition |
| --- | --- |
| `pos_order_item_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `pos_order_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `menu_item_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `quantity` | `int NOT NULL DEFAULT 1` |
| `unit_price` | `decimal(12,2) NOT NULL` |
| `notes` | `varchar(255) NULL` |

## `pos_order_item_modifiers`

| Column | MariaDB definition |
| --- | --- |
| `pos_order_item_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `modifier_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `price_delta` | `decimal(12,2) NOT NULL` |

## `folios`

| Column | MariaDB definition |
| --- | --- |
| `folio_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `folio_type` | `varchar(20) NOT NULL` |
| `reservation_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `guest_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `status` | `varchar(20) NOT NULL` |
| `opened_at` | `datetime(6) NOT NULL` |
| `closed_at` | `datetime(6) NULL` |

## `folio_line_items`

| Column | MariaDB definition |
| --- | --- |
| `line_item_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `folio_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `source_domain` | `varchar(20) NOT NULL` |
| `source_ref_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `description` | `varchar(255) NOT NULL` |
| `quantity` | `decimal(10,2) NOT NULL DEFAULT 1` |
| `gross_amount` | `decimal(12,2) NOT NULL` |
| `discount_amount` | `decimal(12,2) NOT NULL DEFAULT 0.00` |
| `tax_amount` | `decimal(12,2) NOT NULL DEFAULT 0.00` |
| `net_amount` | `decimal(12,2) NOT NULL` |
| `posted_at` | `datetime(6) NOT NULL` |

## `folio_line_tax_breakdowns`

| Column | MariaDB definition |
| --- | --- |
| `tax_breakdown_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `line_item_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `tax_code` | `varchar(30) NOT NULL` |
| `tax_rate_pct` | `decimal(6,3) NOT NULL` |
| `tax_amount` | `decimal(12,2) NOT NULL` |

## `payments`

| Column | MariaDB definition |
| --- | --- |
| `payment_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `folio_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `processed_by_staff_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `payment_method` | `varchar(20) NOT NULL` |
| `status` | `varchar(20) NOT NULL` |
| `amount` | `decimal(12,2) NOT NULL` |
| `provider_auth_ref` | `varchar(120) NULL` |
| `processed_at` | `datetime(6) NOT NULL` |

## `refunds`

| Column | MariaDB definition |
| --- | --- |
| `refund_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `payment_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `approved_by_staff_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `amount` | `decimal(12,2) NOT NULL` |
| `reason` | `varchar(255) NOT NULL` |
| `status` | `varchar(20) NOT NULL` |
| `refunded_at` | `datetime(6) NOT NULL` |

## `night_audits`

| Column | MariaDB definition |
| --- | --- |
| `night_audit_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `audit_business_date` | `date NOT NULL` |
| `run_by_staff_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `status` | `varchar(20) NOT NULL` |
| `rooms_sold` | `int NOT NULL` |
| `adr` | `decimal(12,2) NOT NULL` |
| `revpar` | `decimal(12,2) NOT NULL` |
| `total_room_revenue` | `decimal(14,2) NOT NULL` |
| `total_pos_revenue` | `decimal(14,2) NOT NULL` |
| `total_spa_revenue` | `decimal(14,2) NOT NULL` |
| `total_parking_revenue` | `decimal(14,2) NOT NULL` |
| `total_payments_collected` | `decimal(14,2) NOT NULL` |
| `variance_amount` | `decimal(14,2) NOT NULL DEFAULT 0.00` |
| `completed_at` | `datetime(6) NULL` |

## `daily_revenue_snapshots`

| Column | MariaDB definition |
| --- | --- |
| `snapshot_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `night_audit_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `property_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL` |
| `business_date` | `date NOT NULL` |
| `source_domain` | `varchar(20) NOT NULL` |
| `channel_id` | `char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL` |
| `gross_revenue` | `decimal(14,2) NOT NULL` |
| `discount_total` | `decimal(14,2) NOT NULL` |
| `tax_total` | `decimal(14,2) NOT NULL` |
| `net_revenue` | `decimal(14,2) NOT NULL` |

