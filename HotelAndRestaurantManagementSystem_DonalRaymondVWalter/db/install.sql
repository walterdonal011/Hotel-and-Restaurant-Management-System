-- MariaDB translation of the client's 58-table ERD. Datetimes are UTC.
SET NAMES utf8mb4;

CREATE TABLE `properties` (
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `code` varchar(20) NOT NULL,
  `name` varchar(150) NOT NULL,
  `timezone` varchar(64) NOT NULL,
  `currency_code` char(3) NOT NULL,
  `tax_reg_no` varchar(60) NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  `created_at` datetime(6) NOT NULL,
  PRIMARY KEY (`property_id`),
  UNIQUE KEY `uq_properties_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `roles` (
  `role_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `code` varchar(40) NOT NULL,
  `name` varchar(100) NOT NULL,
  `scope` varchar(20) NOT NULL,
  PRIMARY KEY (`role_id`),
  UNIQUE KEY `uq_roles_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `permissions` (
  `permission_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `code` varchar(80) NOT NULL,
  `description` varchar(255) NULL,
  PRIMARY KEY (`permission_id`),
  UNIQUE KEY `uq_permissions_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `role_permissions` (
  `role_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `permission_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  PRIMARY KEY (`role_id`, `permission_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `staff_users` (
  `staff_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `username` varchar(80) NOT NULL,
  `email` varchar(160) NOT NULL,
  `password_hash` varchar(255) NOT NULL,
  `full_name` varchar(150) NOT NULL,
  `status` varchar(20) NOT NULL DEFAULT 'ACTIVE',
  `last_login_at` datetime(6) NULL,
  `created_at` datetime(6) NOT NULL,
  PRIMARY KEY (`staff_id`),
  UNIQUE KEY `uq_staff_users_username` (`username`),
  UNIQUE KEY `uq_staff_users_email` (`email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `staff_roles` (
  `staff_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `role_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `assigned_at` datetime(6) NOT NULL,
  PRIMARY KEY (`staff_id`, `role_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `audit_logs` (
  `audit_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `actor_staff_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `system_source` varchar(10) NOT NULL,
  `entity_name` varchar(80) NOT NULL,
  `entity_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `action` varchar(40) NOT NULL,
  `before_json` json NULL,
  `after_json` json NULL,
  `ip_address` varchar(45) NULL,
  `occurred_at` datetime(6) NOT NULL,
  PRIMARY KEY (`audit_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `loyalty_tiers` (
  `loyalty_tier_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `code` varchar(30) NOT NULL,
  `name` varchar(80) NOT NULL,
  `rank_order` int NOT NULL,
  `points_multiplier` decimal(5,2) NOT NULL DEFAULT 1.00,
  PRIMARY KEY (`loyalty_tier_id`),
  UNIQUE KEY `uq_loyalty_tiers_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `guests` (
  `guest_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `loyalty_tier_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `first_name` varchar(100) NOT NULL,
  `last_name` varchar(100) NOT NULL,
  `email` varchar(160) NULL,
  `phone` varchar(40) NULL,
  `vip_flag` tinyint(1) NOT NULL DEFAULT 0,
  `loyalty_points` int NOT NULL DEFAULT 0,
  `created_at` datetime(6) NOT NULL,
  PRIMARY KEY (`guest_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `guest_preferences` (
  `preference_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `guest_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `category` varchar(40) NOT NULL,
  `pref_key` varchar(80) NOT NULL,
  `pref_value` varchar(255) NOT NULL,
  PRIMARY KEY (`preference_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `communication_logs` (
  `comm_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `guest_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `reservation_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `channel` varchar(20) NOT NULL,
  `template_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `recipient` varchar(160) NOT NULL,
  `subject` varchar(255) NULL,
  `status` varchar(20) NOT NULL,
  `sent_at` datetime(6) NULL,
  PRIMARY KEY (`comm_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `support_tickets` (
  `ticket_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `guest_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `reporter_staff_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `assignee_staff_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `reservation_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `pos_order_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `category` varchar(40) NOT NULL,
  `priority` varchar(15) NOT NULL,
  `status` varchar(20) NOT NULL,
  `subject` varchar(200) NOT NULL,
  `created_at` datetime(6) NOT NULL,
  `resolved_at` datetime(6) NULL,
  PRIMARY KEY (`ticket_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `document_templates` (
  `template_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `doc_type` varchar(30) NOT NULL,
  `code` varchar(60) NOT NULL,
  `version` int NOT NULL DEFAULT 1,
  `body_template` text NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`template_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `generated_documents` (
  `document_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `template_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `folio_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `payment_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `reservation_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `doc_number` varchar(80) NOT NULL,
  `storage_uri` varchar(500) NOT NULL,
  `issued_at` datetime(6) NOT NULL,
  PRIMARY KEY (`document_id`),
  UNIQUE KEY `uq_generated_documents_doc_number` (`doc_number`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `room_types` (
  `room_type_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `code` varchar(30) NOT NULL,
  `name` varchar(120) NOT NULL,
  `base_occupancy` int NOT NULL,
  `max_occupancy` int NOT NULL,
  `base_rate` decimal(12,2) NOT NULL,
  PRIMARY KEY (`room_type_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `rooms` (
  `room_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `room_type_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `room_number` varchar(20) NOT NULL,
  `floor_number` int NULL,
  `housekeeping_status` varchar(20) NOT NULL,
  `occupancy_status` varchar(20) NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`room_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `room_status_history` (
  `room_status_history_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `room_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `changed_by_staff_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `housekeeping_status` varchar(20) NOT NULL,
  `occupancy_status` varchar(20) NOT NULL,
  `reason` varchar(255) NULL,
  `changed_at` datetime(6) NOT NULL,
  PRIMARY KEY (`room_status_history_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `rate_periods` (
  `rate_period_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `name` varchar(100) NOT NULL,
  `start_date` date NOT NULL,
  `end_date` date NOT NULL,
  `season_type` varchar(20) NOT NULL,
  PRIMARY KEY (`rate_period_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `dynamic_pricing_rules` (
  `pricing_rule_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `room_type_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `rate_period_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `occupancy_threshold_pct` decimal(5,2) NULL,
  `adjustment_type` varchar(15) NOT NULL,
  `adjustment_value` decimal(10,2) NOT NULL,
  `priority` int NOT NULL DEFAULT 100,
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`pricing_rule_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `promotions` (
  `promotion_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `promo_code` varchar(40) NOT NULL,
  `discount_type` varchar(15) NOT NULL,
  `discount_value` decimal(10,2) NOT NULL,
  `valid_from` date NOT NULL,
  `valid_to` date NOT NULL,
  PRIMARY KEY (`promotion_id`),
  UNIQUE KEY `uq_promotions_promo_code` (`promo_code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `booking_restrictions` (
  `restriction_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `room_type_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `rate_period_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `target_date` date NOT NULL,
  `min_los` int NULL,
  `max_los` int NULL,
  `closed_to_arrival` tinyint(1) NOT NULL DEFAULT 0,
  `closed_to_departure` tinyint(1) NOT NULL DEFAULT 0,
  `stop_sell` tinyint(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (`restriction_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `booking_channels` (
  `channel_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `code` varchar(30) NOT NULL,
  `name` varchar(100) NOT NULL,
  `channel_type` varchar(20) NOT NULL,
  `commission_pct` decimal(5,2) NOT NULL DEFAULT 0.00,
  PRIMARY KEY (`channel_id`),
  UNIQUE KEY `uq_booking_channels_code` (`code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `group_bookings` (
  `group_booking_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `group_name` varchar(160) NOT NULL,
  `contact_guest_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `master_folio_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `arrival_date` date NOT NULL,
  `departure_date` date NOT NULL,
  `status` varchar(20) NOT NULL,
  PRIMARY KEY (`group_booking_id`),
  UNIQUE KEY `uq_group_bookings_master_folio_id` (`master_folio_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `reservations` (
  `reservation_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `channel_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `group_booking_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `primary_guest_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `promotion_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `confirmation_code` varchar(40) NOT NULL,
  `check_in_date` date NOT NULL,
  `check_out_date` date NOT NULL,
  `adults` int NOT NULL DEFAULT 1,
  `children` int NOT NULL DEFAULT 0,
  `status` varchar(20) NOT NULL,
  `created_at` datetime(6) NOT NULL,
  PRIMARY KEY (`reservation_id`),
  UNIQUE KEY `uq_reservations_confirmation_code` (`confirmation_code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `reservation_rooms` (
  `reservation_room_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `reservation_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `room_type_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `room_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `nightly_rate` decimal(12,2) NOT NULL,
  `actual_check_in_at` datetime(6) NULL,
  `actual_check_out_at` datetime(6) NULL,
  PRIMARY KEY (`reservation_room_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `reservation_guests` (
  `reservation_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `guest_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `is_primary` tinyint(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (`reservation_id`, `guest_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `extra_charges_catalog` (
  `extra_charge_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `code` varchar(30) NOT NULL,
  `name` varchar(120) NOT NULL,
  `unit_price` decimal(12,2) NOT NULL,
  `charge_category` varchar(30) NOT NULL,
  PRIMARY KEY (`extra_charge_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `reservation_extra_charges` (
  `res_extra_charge_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `reservation_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `extra_charge_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `quantity` int NOT NULL DEFAULT 1,
  `unit_price` decimal(12,2) NOT NULL,
  PRIMARY KEY (`res_extra_charge_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `housekeeping_tasks` (
  `task_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `room_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `reservation_room_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `assigned_staff_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `task_type` varchar(20) NOT NULL,
  `status` varchar(20) NOT NULL,
  `scheduled_for` date NOT NULL,
  `completed_at` datetime(6) NULL,
  PRIMARY KEY (`task_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `parking_spaces` (
  `parking_space_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `zone_code` varchar(20) NOT NULL,
  `space_number` varchar(20) NOT NULL,
  `space_type` varchar(20) NOT NULL,
  `hourly_rate` decimal(10,2) NOT NULL DEFAULT 0.00,
  PRIMARY KEY (`parking_space_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `parking_passes` (
  `parking_pass_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `parking_space_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `reservation_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `guest_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `vehicle_plate` varchar(25) NOT NULL,
  `pass_type` varchar(20) NOT NULL,
  `valid_from` datetime(6) NOT NULL,
  `valid_to` datetime(6) NOT NULL,
  `status` varchar(20) NOT NULL,
  PRIMARY KEY (`parking_pass_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `spa_services` (
  `spa_service_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `code` varchar(30) NOT NULL,
  `name` varchar(140) NOT NULL,
  `duration_min` int NOT NULL,
  `base_price` decimal(12,2) NOT NULL,
  PRIMARY KEY (`spa_service_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `therapists` (
  `therapist_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `staff_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `license_no` varchar(60) NULL,
  `specialty` varchar(120) NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`therapist_id`),
  UNIQUE KEY `uq_therapists_staff_id` (`staff_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `spa_bookings` (
  `spa_booking_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `spa_service_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `therapist_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `guest_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `reservation_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `start_at` datetime(6) NOT NULL,
  `end_at` datetime(6) NOT NULL,
  `status` varchar(20) NOT NULL,
  `quoted_price` decimal(12,2) NOT NULL,
  PRIMARY KEY (`spa_booking_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `dining_areas` (
  `dining_area_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `name` varchar(100) NOT NULL,
  `area_type` varchar(20) NOT NULL,
  PRIMARY KEY (`dining_area_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `dining_tables` (
  `dining_table_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `dining_area_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `table_code` varchar(20) NOT NULL,
  `seat_capacity` int NOT NULL,
  `status` varchar(20) NOT NULL,
  PRIMARY KEY (`dining_table_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `menu_categories` (
  `menu_category_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `parent_category_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `name` varchar(100) NOT NULL,
  `sort_order` int NOT NULL DEFAULT 0,
  PRIMARY KEY (`menu_category_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `menu_items` (
  `menu_item_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `menu_category_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `sku` varchar(40) NOT NULL,
  `name` varchar(150) NOT NULL,
  `price` decimal(12,2) NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`menu_item_id`),
  UNIQUE KEY `uq_menu_items_sku` (`sku`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `menu_modifiers` (
  `modifier_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `name` varchar(100) NOT NULL,
  `price_delta` decimal(12,2) NOT NULL DEFAULT 0.00,
  PRIMARY KEY (`modifier_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `menu_item_modifiers` (
  `menu_item_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `modifier_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `is_required` tinyint(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (`menu_item_id`, `modifier_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `suppliers` (
  `supplier_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `name` varchar(160) NOT NULL,
  `contact_email` varchar(160) NULL,
  `payment_terms` varchar(60) NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`supplier_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `inventory_items` (
  `inventory_item_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `sku` varchar(50) NOT NULL,
  `name` varchar(160) NOT NULL,
  `uom` varchar(20) NOT NULL,
  `reorder_level` decimal(12,3) NOT NULL DEFAULT 0,
  `current_qty` decimal(12,3) NOT NULL DEFAULT 0,
  PRIMARY KEY (`inventory_item_id`),
  UNIQUE KEY `uq_inventory_items_sku` (`sku`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `recipe_bom` (
  `bom_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `menu_item_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `inventory_item_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `qty_required` decimal(12,4) NOT NULL,
  `waste_factor_pct` decimal(5,2) NOT NULL DEFAULT 0.00,
  PRIMARY KEY (`bom_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `purchase_orders` (
  `po_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `supplier_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `po_number` varchar(50) NOT NULL,
  `status` varchar(20) NOT NULL,
  `ordered_at` datetime(6) NOT NULL,
  PRIMARY KEY (`po_id`),
  UNIQUE KEY `uq_purchase_orders_po_number` (`po_number`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `purchase_order_lines` (
  `po_line_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `po_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `inventory_item_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `ordered_qty` decimal(12,3) NOT NULL,
  `unit_cost` decimal(12,4) NOT NULL,
  PRIMARY KEY (`po_line_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `receiving_records` (
  `receiving_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `po_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `received_by_staff_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `receipt_number` varchar(50) NOT NULL,
  `received_at` datetime(6) NOT NULL,
  PRIMARY KEY (`receiving_id`),
  UNIQUE KEY `uq_receiving_records_receipt_number` (`receipt_number`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `stock_movements` (
  `movement_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `inventory_item_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `receiving_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `pos_order_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `actor_staff_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `movement_type` varchar(20) NOT NULL,
  `qty_delta` decimal(12,3) NOT NULL,
  `reason` varchar(255) NULL,
  `occurred_at` datetime(6) NOT NULL,
  PRIMARY KEY (`movement_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `pos_orders` (
  `pos_order_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `order_type` varchar(20) NOT NULL,
  `status` varchar(20) NOT NULL,
  `guest_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `reservation_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `server_staff_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `opened_at` datetime(6) NOT NULL,
  `closed_at` datetime(6) NULL,
  PRIMARY KEY (`pos_order_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `pos_order_table_assignments` (
  `pos_order_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `dining_table_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `assigned_at` datetime(6) NOT NULL,
  PRIMARY KEY (`pos_order_id`, `dining_table_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `pos_order_items` (
  `pos_order_item_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `pos_order_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `menu_item_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `quantity` int NOT NULL DEFAULT 1,
  `unit_price` decimal(12,2) NOT NULL,
  `notes` varchar(255) NULL,
  PRIMARY KEY (`pos_order_item_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `pos_order_item_modifiers` (
  `pos_order_item_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `modifier_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `price_delta` decimal(12,2) NOT NULL,
  PRIMARY KEY (`pos_order_item_id`, `modifier_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `folios` (
  `folio_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `folio_type` varchar(20) NOT NULL,
  `reservation_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `guest_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `status` varchar(20) NOT NULL,
  `opened_at` datetime(6) NOT NULL,
  `closed_at` datetime(6) NULL,
  PRIMARY KEY (`folio_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `folio_line_items` (
  `line_item_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `folio_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `source_domain` varchar(20) NOT NULL,
  `source_ref_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `description` varchar(255) NOT NULL,
  `quantity` decimal(10,2) NOT NULL DEFAULT 1,
  `gross_amount` decimal(12,2) NOT NULL,
  `discount_amount` decimal(12,2) NOT NULL DEFAULT 0.00,
  `tax_amount` decimal(12,2) NOT NULL DEFAULT 0.00,
  `net_amount` decimal(12,2) NOT NULL,
  `posted_at` datetime(6) NOT NULL,
  PRIMARY KEY (`line_item_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `folio_line_tax_breakdowns` (
  `tax_breakdown_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `line_item_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `tax_code` varchar(30) NOT NULL,
  `tax_rate_pct` decimal(6,3) NOT NULL,
  `tax_amount` decimal(12,2) NOT NULL,
  PRIMARY KEY (`tax_breakdown_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `payments` (
  `payment_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `folio_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `processed_by_staff_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `payment_method` varchar(20) NOT NULL,
  `status` varchar(20) NOT NULL,
  `amount` decimal(12,2) NOT NULL,
  `provider_auth_ref` varchar(120) NULL,
  `processed_at` datetime(6) NOT NULL,
  PRIMARY KEY (`payment_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `refunds` (
  `refund_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `payment_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `approved_by_staff_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `amount` decimal(12,2) NOT NULL,
  `reason` varchar(255) NOT NULL,
  `status` varchar(20) NOT NULL,
  `refunded_at` datetime(6) NOT NULL,
  PRIMARY KEY (`refund_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `night_audits` (
  `night_audit_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `audit_business_date` date NOT NULL,
  `run_by_staff_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `status` varchar(20) NOT NULL,
  `rooms_sold` int NOT NULL,
  `adr` decimal(12,2) NOT NULL,
  `revpar` decimal(12,2) NOT NULL,
  `total_room_revenue` decimal(14,2) NOT NULL,
  `total_pos_revenue` decimal(14,2) NOT NULL,
  `total_spa_revenue` decimal(14,2) NOT NULL,
  `total_parking_revenue` decimal(14,2) NOT NULL,
  `total_payments_collected` decimal(14,2) NOT NULL,
  `variance_amount` decimal(14,2) NOT NULL DEFAULT 0.00,
  `completed_at` datetime(6) NULL,
  PRIMARY KEY (`night_audit_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `daily_revenue_snapshots` (
  `snapshot_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `night_audit_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `property_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
  `business_date` date NOT NULL,
  `source_domain` varchar(20) NOT NULL,
  `channel_id` char(36) CHARACTER SET ascii COLLATE ascii_general_ci NULL,
  `gross_revenue` decimal(14,2) NOT NULL,
  `discount_total` decimal(14,2) NOT NULL,
  `tax_total` decimal(14,2) NOT NULL,
  `net_revenue` decimal(14,2) NOT NULL,
  PRIMARY KEY (`snapshot_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

ALTER TABLE `roles` ADD CONSTRAINT `fk_roles_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `role_permissions` ADD CONSTRAINT `fk_role_permissions_role_id_roles` FOREIGN KEY (`role_id`) REFERENCES `roles` (`role_id`);
ALTER TABLE `role_permissions` ADD CONSTRAINT `fk_role_permissions_permission_id_permissions` FOREIGN KEY (`permission_id`) REFERENCES `permissions` (`permission_id`);
ALTER TABLE `staff_users` ADD CONSTRAINT `fk_staff_users_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `staff_roles` ADD CONSTRAINT `fk_staff_roles_staff_id_staff_users` FOREIGN KEY (`staff_id`) REFERENCES `staff_users` (`staff_id`);
ALTER TABLE `staff_roles` ADD CONSTRAINT `fk_staff_roles_role_id_roles` FOREIGN KEY (`role_id`) REFERENCES `roles` (`role_id`);
ALTER TABLE `audit_logs` ADD CONSTRAINT `fk_audit_logs_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `audit_logs` ADD CONSTRAINT `fk_audit_logs_actor_staff_id_staff_users` FOREIGN KEY (`actor_staff_id`) REFERENCES `staff_users` (`staff_id`);
ALTER TABLE `guests` ADD CONSTRAINT `fk_guests_loyalty_tier_id_loyalty_tiers` FOREIGN KEY (`loyalty_tier_id`) REFERENCES `loyalty_tiers` (`loyalty_tier_id`);
ALTER TABLE `guest_preferences` ADD CONSTRAINT `fk_guest_preferences_guest_id_guests` FOREIGN KEY (`guest_id`) REFERENCES `guests` (`guest_id`);
ALTER TABLE `communication_logs` ADD CONSTRAINT `fk_communication_logs_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `communication_logs` ADD CONSTRAINT `fk_communication_logs_guest_id_guests` FOREIGN KEY (`guest_id`) REFERENCES `guests` (`guest_id`);
ALTER TABLE `communication_logs` ADD CONSTRAINT `fk_communication_logs_reservation_id_reservations` FOREIGN KEY (`reservation_id`) REFERENCES `reservations` (`reservation_id`);
ALTER TABLE `communication_logs` ADD CONSTRAINT `fk_communication_logs_template_id_document_templates` FOREIGN KEY (`template_id`) REFERENCES `document_templates` (`template_id`);
ALTER TABLE `support_tickets` ADD CONSTRAINT `fk_support_tickets_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `support_tickets` ADD CONSTRAINT `fk_support_tickets_guest_id_guests` FOREIGN KEY (`guest_id`) REFERENCES `guests` (`guest_id`);
ALTER TABLE `support_tickets` ADD CONSTRAINT `fk_support_tickets_reporter_staff_id_staff_users` FOREIGN KEY (`reporter_staff_id`) REFERENCES `staff_users` (`staff_id`);
ALTER TABLE `support_tickets` ADD CONSTRAINT `fk_support_tickets_assignee_staff_id_staff_users` FOREIGN KEY (`assignee_staff_id`) REFERENCES `staff_users` (`staff_id`);
ALTER TABLE `support_tickets` ADD CONSTRAINT `fk_support_tickets_reservation_id_reservations` FOREIGN KEY (`reservation_id`) REFERENCES `reservations` (`reservation_id`);
ALTER TABLE `support_tickets` ADD CONSTRAINT `fk_support_tickets_pos_order_id_pos_orders` FOREIGN KEY (`pos_order_id`) REFERENCES `pos_orders` (`pos_order_id`);
ALTER TABLE `document_templates` ADD CONSTRAINT `fk_document_templates_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `generated_documents` ADD CONSTRAINT `fk_generated_documents_template_id_document_templates` FOREIGN KEY (`template_id`) REFERENCES `document_templates` (`template_id`);
ALTER TABLE `generated_documents` ADD CONSTRAINT `fk_generated_documents_folio_id_folios` FOREIGN KEY (`folio_id`) REFERENCES `folios` (`folio_id`);
ALTER TABLE `generated_documents` ADD CONSTRAINT `fk_generated_documents_payment_id_payments` FOREIGN KEY (`payment_id`) REFERENCES `payments` (`payment_id`);
ALTER TABLE `generated_documents` ADD CONSTRAINT `fk_generated_documents_reservation_id_reservations` FOREIGN KEY (`reservation_id`) REFERENCES `reservations` (`reservation_id`);
ALTER TABLE `room_types` ADD CONSTRAINT `fk_room_types_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `rooms` ADD CONSTRAINT `fk_rooms_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `rooms` ADD CONSTRAINT `fk_rooms_room_type_id_room_types` FOREIGN KEY (`room_type_id`) REFERENCES `room_types` (`room_type_id`);
ALTER TABLE `room_status_history` ADD CONSTRAINT `fk_room_status_history_room_id_rooms` FOREIGN KEY (`room_id`) REFERENCES `rooms` (`room_id`);
ALTER TABLE `room_status_history` ADD CONSTRAINT `fk_room_status_history_changed_by_staff_id_staff_users` FOREIGN KEY (`changed_by_staff_id`) REFERENCES `staff_users` (`staff_id`);
ALTER TABLE `rate_periods` ADD CONSTRAINT `fk_rate_periods_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `dynamic_pricing_rules` ADD CONSTRAINT `fk_dynamic_pricing_rules_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `dynamic_pricing_rules` ADD CONSTRAINT `fk_dynamic_pricing_rules_room_type_id_room_types` FOREIGN KEY (`room_type_id`) REFERENCES `room_types` (`room_type_id`);
ALTER TABLE `dynamic_pricing_rules` ADD CONSTRAINT `fk_dynamic_pricing_rules_rate_period_id_rate_periods` FOREIGN KEY (`rate_period_id`) REFERENCES `rate_periods` (`rate_period_id`);
ALTER TABLE `promotions` ADD CONSTRAINT `fk_promotions_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `booking_restrictions` ADD CONSTRAINT `fk_booking_restrictions_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `booking_restrictions` ADD CONSTRAINT `fk_booking_restrictions_room_type_id_room_types` FOREIGN KEY (`room_type_id`) REFERENCES `room_types` (`room_type_id`);
ALTER TABLE `booking_restrictions` ADD CONSTRAINT `fk_booking_restrictions_rate_period_id_rate_periods` FOREIGN KEY (`rate_period_id`) REFERENCES `rate_periods` (`rate_period_id`);
ALTER TABLE `group_bookings` ADD CONSTRAINT `fk_group_bookings_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `group_bookings` ADD CONSTRAINT `fk_group_bookings_contact_guest_id_guests` FOREIGN KEY (`contact_guest_id`) REFERENCES `guests` (`guest_id`);
ALTER TABLE `group_bookings` ADD CONSTRAINT `fk_group_bookings_master_folio_id_folios` FOREIGN KEY (`master_folio_id`) REFERENCES `folios` (`folio_id`);
ALTER TABLE `reservations` ADD CONSTRAINT `fk_reservations_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `reservations` ADD CONSTRAINT `fk_reservations_channel_id_booking_channels` FOREIGN KEY (`channel_id`) REFERENCES `booking_channels` (`channel_id`);
ALTER TABLE `reservations` ADD CONSTRAINT `fk_reservations_group_booking_id_group_bookings` FOREIGN KEY (`group_booking_id`) REFERENCES `group_bookings` (`group_booking_id`);
ALTER TABLE `reservations` ADD CONSTRAINT `fk_reservations_primary_guest_id_guests` FOREIGN KEY (`primary_guest_id`) REFERENCES `guests` (`guest_id`);
ALTER TABLE `reservations` ADD CONSTRAINT `fk_reservations_promotion_id_promotions` FOREIGN KEY (`promotion_id`) REFERENCES `promotions` (`promotion_id`);
ALTER TABLE `reservation_rooms` ADD CONSTRAINT `fk_reservation_rooms_reservation_id_reservations` FOREIGN KEY (`reservation_id`) REFERENCES `reservations` (`reservation_id`);
ALTER TABLE `reservation_rooms` ADD CONSTRAINT `fk_reservation_rooms_room_type_id_room_types` FOREIGN KEY (`room_type_id`) REFERENCES `room_types` (`room_type_id`);
ALTER TABLE `reservation_rooms` ADD CONSTRAINT `fk_reservation_rooms_room_id_rooms` FOREIGN KEY (`room_id`) REFERENCES `rooms` (`room_id`);
ALTER TABLE `reservation_guests` ADD CONSTRAINT `fk_reservation_guests_reservation_id_reservations` FOREIGN KEY (`reservation_id`) REFERENCES `reservations` (`reservation_id`);
ALTER TABLE `reservation_guests` ADD CONSTRAINT `fk_reservation_guests_guest_id_guests` FOREIGN KEY (`guest_id`) REFERENCES `guests` (`guest_id`);
ALTER TABLE `extra_charges_catalog` ADD CONSTRAINT `fk_extra_charges_catalog_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `reservation_extra_charges` ADD CONSTRAINT `fk_reservation_extra_charges_reservation_id_reservations` FOREIGN KEY (`reservation_id`) REFERENCES `reservations` (`reservation_id`);
ALTER TABLE `reservation_extra_charges` ADD CONSTRAINT `fk_reservation_extra_charges_extra_charge_id_extra_ch_bdcdd86b86` FOREIGN KEY (`extra_charge_id`) REFERENCES `extra_charges_catalog` (`extra_charge_id`);
ALTER TABLE `housekeeping_tasks` ADD CONSTRAINT `fk_housekeeping_tasks_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `housekeeping_tasks` ADD CONSTRAINT `fk_housekeeping_tasks_room_id_rooms` FOREIGN KEY (`room_id`) REFERENCES `rooms` (`room_id`);
ALTER TABLE `housekeeping_tasks` ADD CONSTRAINT `fk_housekeeping_tasks_reservation_room_id_reservation_rooms` FOREIGN KEY (`reservation_room_id`) REFERENCES `reservation_rooms` (`reservation_room_id`);
ALTER TABLE `housekeeping_tasks` ADD CONSTRAINT `fk_housekeeping_tasks_assigned_staff_id_staff_users` FOREIGN KEY (`assigned_staff_id`) REFERENCES `staff_users` (`staff_id`);
ALTER TABLE `parking_spaces` ADD CONSTRAINT `fk_parking_spaces_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `parking_passes` ADD CONSTRAINT `fk_parking_passes_parking_space_id_parking_spaces` FOREIGN KEY (`parking_space_id`) REFERENCES `parking_spaces` (`parking_space_id`);
ALTER TABLE `parking_passes` ADD CONSTRAINT `fk_parking_passes_reservation_id_reservations` FOREIGN KEY (`reservation_id`) REFERENCES `reservations` (`reservation_id`);
ALTER TABLE `parking_passes` ADD CONSTRAINT `fk_parking_passes_guest_id_guests` FOREIGN KEY (`guest_id`) REFERENCES `guests` (`guest_id`);
ALTER TABLE `spa_services` ADD CONSTRAINT `fk_spa_services_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `therapists` ADD CONSTRAINT `fk_therapists_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `therapists` ADD CONSTRAINT `fk_therapists_staff_id_staff_users` FOREIGN KEY (`staff_id`) REFERENCES `staff_users` (`staff_id`);
ALTER TABLE `spa_bookings` ADD CONSTRAINT `fk_spa_bookings_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `spa_bookings` ADD CONSTRAINT `fk_spa_bookings_spa_service_id_spa_services` FOREIGN KEY (`spa_service_id`) REFERENCES `spa_services` (`spa_service_id`);
ALTER TABLE `spa_bookings` ADD CONSTRAINT `fk_spa_bookings_therapist_id_therapists` FOREIGN KEY (`therapist_id`) REFERENCES `therapists` (`therapist_id`);
ALTER TABLE `spa_bookings` ADD CONSTRAINT `fk_spa_bookings_guest_id_guests` FOREIGN KEY (`guest_id`) REFERENCES `guests` (`guest_id`);
ALTER TABLE `spa_bookings` ADD CONSTRAINT `fk_spa_bookings_reservation_id_reservations` FOREIGN KEY (`reservation_id`) REFERENCES `reservations` (`reservation_id`);
ALTER TABLE `dining_areas` ADD CONSTRAINT `fk_dining_areas_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `dining_tables` ADD CONSTRAINT `fk_dining_tables_dining_area_id_dining_areas` FOREIGN KEY (`dining_area_id`) REFERENCES `dining_areas` (`dining_area_id`);
ALTER TABLE `menu_categories` ADD CONSTRAINT `fk_menu_categories_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `menu_categories` ADD CONSTRAINT `fk_menu_categories_parent_category_id_menu_categories` FOREIGN KEY (`parent_category_id`) REFERENCES `menu_categories` (`menu_category_id`);
ALTER TABLE `menu_items` ADD CONSTRAINT `fk_menu_items_menu_category_id_menu_categories` FOREIGN KEY (`menu_category_id`) REFERENCES `menu_categories` (`menu_category_id`);
ALTER TABLE `menu_modifiers` ADD CONSTRAINT `fk_menu_modifiers_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `menu_item_modifiers` ADD CONSTRAINT `fk_menu_item_modifiers_menu_item_id_menu_items` FOREIGN KEY (`menu_item_id`) REFERENCES `menu_items` (`menu_item_id`);
ALTER TABLE `menu_item_modifiers` ADD CONSTRAINT `fk_menu_item_modifiers_modifier_id_menu_modifiers` FOREIGN KEY (`modifier_id`) REFERENCES `menu_modifiers` (`modifier_id`);
ALTER TABLE `suppliers` ADD CONSTRAINT `fk_suppliers_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `inventory_items` ADD CONSTRAINT `fk_inventory_items_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `recipe_bom` ADD CONSTRAINT `fk_recipe_bom_menu_item_id_menu_items` FOREIGN KEY (`menu_item_id`) REFERENCES `menu_items` (`menu_item_id`);
ALTER TABLE `recipe_bom` ADD CONSTRAINT `fk_recipe_bom_inventory_item_id_inventory_items` FOREIGN KEY (`inventory_item_id`) REFERENCES `inventory_items` (`inventory_item_id`);
ALTER TABLE `purchase_orders` ADD CONSTRAINT `fk_purchase_orders_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `purchase_orders` ADD CONSTRAINT `fk_purchase_orders_supplier_id_suppliers` FOREIGN KEY (`supplier_id`) REFERENCES `suppliers` (`supplier_id`);
ALTER TABLE `purchase_order_lines` ADD CONSTRAINT `fk_purchase_order_lines_po_id_purchase_orders` FOREIGN KEY (`po_id`) REFERENCES `purchase_orders` (`po_id`);
ALTER TABLE `purchase_order_lines` ADD CONSTRAINT `fk_purchase_order_lines_inventory_item_id_inventory_items` FOREIGN KEY (`inventory_item_id`) REFERENCES `inventory_items` (`inventory_item_id`);
ALTER TABLE `receiving_records` ADD CONSTRAINT `fk_receiving_records_po_id_purchase_orders` FOREIGN KEY (`po_id`) REFERENCES `purchase_orders` (`po_id`);
ALTER TABLE `receiving_records` ADD CONSTRAINT `fk_receiving_records_received_by_staff_id_staff_users` FOREIGN KEY (`received_by_staff_id`) REFERENCES `staff_users` (`staff_id`);
ALTER TABLE `stock_movements` ADD CONSTRAINT `fk_stock_movements_inventory_item_id_inventory_items` FOREIGN KEY (`inventory_item_id`) REFERENCES `inventory_items` (`inventory_item_id`);
ALTER TABLE `stock_movements` ADD CONSTRAINT `fk_stock_movements_receiving_id_receiving_records` FOREIGN KEY (`receiving_id`) REFERENCES `receiving_records` (`receiving_id`);
ALTER TABLE `stock_movements` ADD CONSTRAINT `fk_stock_movements_pos_order_id_pos_orders` FOREIGN KEY (`pos_order_id`) REFERENCES `pos_orders` (`pos_order_id`);
ALTER TABLE `stock_movements` ADD CONSTRAINT `fk_stock_movements_actor_staff_id_staff_users` FOREIGN KEY (`actor_staff_id`) REFERENCES `staff_users` (`staff_id`);
ALTER TABLE `pos_orders` ADD CONSTRAINT `fk_pos_orders_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `pos_orders` ADD CONSTRAINT `fk_pos_orders_guest_id_guests` FOREIGN KEY (`guest_id`) REFERENCES `guests` (`guest_id`);
ALTER TABLE `pos_orders` ADD CONSTRAINT `fk_pos_orders_reservation_id_reservations` FOREIGN KEY (`reservation_id`) REFERENCES `reservations` (`reservation_id`);
ALTER TABLE `pos_orders` ADD CONSTRAINT `fk_pos_orders_server_staff_id_staff_users` FOREIGN KEY (`server_staff_id`) REFERENCES `staff_users` (`staff_id`);
ALTER TABLE `pos_order_table_assignments` ADD CONSTRAINT `fk_pos_order_table_assignments_pos_order_id_pos_orders` FOREIGN KEY (`pos_order_id`) REFERENCES `pos_orders` (`pos_order_id`);
ALTER TABLE `pos_order_table_assignments` ADD CONSTRAINT `fk_pos_order_table_assignments_dining_table_id_dining_tables` FOREIGN KEY (`dining_table_id`) REFERENCES `dining_tables` (`dining_table_id`);
ALTER TABLE `pos_order_items` ADD CONSTRAINT `fk_pos_order_items_pos_order_id_pos_orders` FOREIGN KEY (`pos_order_id`) REFERENCES `pos_orders` (`pos_order_id`);
ALTER TABLE `pos_order_items` ADD CONSTRAINT `fk_pos_order_items_menu_item_id_menu_items` FOREIGN KEY (`menu_item_id`) REFERENCES `menu_items` (`menu_item_id`);
ALTER TABLE `pos_order_item_modifiers` ADD CONSTRAINT `fk_pos_order_item_modifiers_pos_order_item_id_pos_order_items` FOREIGN KEY (`pos_order_item_id`) REFERENCES `pos_order_items` (`pos_order_item_id`);
ALTER TABLE `pos_order_item_modifiers` ADD CONSTRAINT `fk_pos_order_item_modifiers_modifier_id_menu_modifiers` FOREIGN KEY (`modifier_id`) REFERENCES `menu_modifiers` (`modifier_id`);
ALTER TABLE `folios` ADD CONSTRAINT `fk_folios_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `folios` ADD CONSTRAINT `fk_folios_reservation_id_reservations` FOREIGN KEY (`reservation_id`) REFERENCES `reservations` (`reservation_id`);
ALTER TABLE `folios` ADD CONSTRAINT `fk_folios_guest_id_guests` FOREIGN KEY (`guest_id`) REFERENCES `guests` (`guest_id`);
ALTER TABLE `folio_line_items` ADD CONSTRAINT `fk_folio_line_items_folio_id_folios` FOREIGN KEY (`folio_id`) REFERENCES `folios` (`folio_id`);
ALTER TABLE `folio_line_tax_breakdowns` ADD CONSTRAINT `fk_folio_line_tax_breakdowns_line_item_id_folio_line_items` FOREIGN KEY (`line_item_id`) REFERENCES `folio_line_items` (`line_item_id`);
ALTER TABLE `payments` ADD CONSTRAINT `fk_payments_folio_id_folios` FOREIGN KEY (`folio_id`) REFERENCES `folios` (`folio_id`);
ALTER TABLE `payments` ADD CONSTRAINT `fk_payments_processed_by_staff_id_staff_users` FOREIGN KEY (`processed_by_staff_id`) REFERENCES `staff_users` (`staff_id`);
ALTER TABLE `refunds` ADD CONSTRAINT `fk_refunds_payment_id_payments` FOREIGN KEY (`payment_id`) REFERENCES `payments` (`payment_id`);
ALTER TABLE `refunds` ADD CONSTRAINT `fk_refunds_approved_by_staff_id_staff_users` FOREIGN KEY (`approved_by_staff_id`) REFERENCES `staff_users` (`staff_id`);
ALTER TABLE `night_audits` ADD CONSTRAINT `fk_night_audits_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `night_audits` ADD CONSTRAINT `fk_night_audits_run_by_staff_id_staff_users` FOREIGN KEY (`run_by_staff_id`) REFERENCES `staff_users` (`staff_id`);
ALTER TABLE `daily_revenue_snapshots` ADD CONSTRAINT `fk_daily_revenue_snapshots_night_audit_id_night_audits` FOREIGN KEY (`night_audit_id`) REFERENCES `night_audits` (`night_audit_id`);
ALTER TABLE `daily_revenue_snapshots` ADD CONSTRAINT `fk_daily_revenue_snapshots_property_id_properties` FOREIGN KEY (`property_id`) REFERENCES `properties` (`property_id`);
ALTER TABLE `daily_revenue_snapshots` ADD CONSTRAINT `fk_daily_revenue_snapshots_channel_id_booking_channels` FOREIGN KEY (`channel_id`) REFERENCES `booking_channels` (`channel_id`);
